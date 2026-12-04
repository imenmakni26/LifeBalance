using System;
using System.Linq;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Models.Entities;
using LifeBalance.Avalonia.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LifeBalance.Tests
{
    public sealed class BusinessLogicTests
    {
        [Fact]
        public async Task TaskBoard_PreventsCrossBoardMove_And_UpdatesCompletionTimestamp()
        {
            await using var factory = new SqliteTestDbFactory();
            var userId = await factory.SeedUserAsync();
            var svc = new TaskBoardService(factory);

            var boards = await svc.GetBoardsEnsuringDefaultAsync(userId);
            var board1 = boards[0];
            var board2 = await svc.CreateBoardAsync(userId, "Board 2");

            var cols1 = await svc.GetColumnsWithTasksAsync(userId, board1.Id);
            var cols2 = await svc.GetColumnsWithTasksAsync(userId, board2.Id);

            await svc.AddTaskAsync(userId, cols1[0].Id, "Task 1", (int)TaskPriority.High);
            cols1 = await svc.GetColumnsWithTasksAsync(userId, board1.Id);
            var task = cols1[0].Tasks[0];

            // Attempt cross-board move -> should be ignored
            await svc.MoveOrReorderTaskAsync(userId, task.Id, cols2[0].Id);
            cols1 = await svc.GetColumnsWithTasksAsync(userId, board1.Id);
            Assert.Single(cols1[0].Tasks);

            // Move to Completed column on same board -> sets CompletedAt
            var completedCol = cols1.First(c => c.IsCompleted);
            await svc.MoveOrReorderTaskAsync(userId, task.Id, completedCol.Id);
            cols1 = await svc.GetColumnsWithTasksAsync(userId, board1.Id);
            Assert.NotNull(cols1.First(c => c.Id == completedCol.Id).Tasks[0].CompletedAt);

            // Move back to Todo -> clears CompletedAt
            await svc.MoveOrReorderTaskAsync(userId, task.Id, cols1[0].Id);
            cols1 = await svc.GetColumnsWithTasksAsync(userId, board1.Id);
            Assert.Null(cols1[0].Tasks[0].CompletedAt);
        }

        [Fact]
        public async Task HabitService_CalculatesStreaksForAllFrequencies_And_PreventsDuplicates()
        {
            await using var factory = new SqliteTestDbFactory();
            var userId = await factory.SeedUserAsync();
            var svc = new HabitService(factory);

            await svc.AddHabitAsync(userId, "Daily Habit", (int)HabitFrequency.Daily);
            await svc.AddHabitAsync(userId, "Weekly Habit", (int)HabitFrequency.Weekly);
            await svc.AddHabitAsync(userId, "Monthly Habit", (int)HabitFrequency.Monthly);

            var habits = await svc.GetHabitsAsync(userId);
            var daily = habits.First(h => h.Name == "Daily Habit");
            var weekly = habits.First(h => h.Name == "Weekly Habit");
            var monthly = habits.First(h => h.Name == "Monthly Habit");

            // Set StartDate in the past so historical completions are valid
            await using (var db = await factory.CreateDbContextAsync())
            {
                foreach (var h in await db.Habitudes.ToListAsync())
                    h.DateDebut = DateTime.Today.AddMonths(-3);
                await db.SaveChangesAsync();
            }

            // Daily: today & yesterday -> streak 2
            Assert.True(await svc.ValidateTodayAsync(userId, daily.Id));
            Assert.False(await svc.ValidateTodayAsync(userId, daily.Id)); // duplicate today
            await svc.ToggleDayCompletionAsync(userId, daily.Id, DateTime.Today.AddDays(-1));

            // Weekly: this week & last week -> streak 2
            await svc.ToggleDayCompletionAsync(userId, weekly.Id, DateTime.Today);
            await svc.ToggleDayCompletionAsync(userId, weekly.Id, DateTime.Today.AddDays(-7));

            // Monthly: this month & last month -> streak 2
            await svc.ToggleDayCompletionAsync(userId, monthly.Id, DateTime.Today);
            await svc.ToggleDayCompletionAsync(userId, monthly.Id, DateTime.Today.AddMonths(-1));

            // Future date should be rejected
            Assert.False(await svc.ToggleDayCompletionAsync(userId, daily.Id, DateTime.Today.AddDays(1)));

            habits = await svc.GetHabitsAsync(userId);
            Assert.Equal(2, habits.First(h => h.Id == daily.Id).CurrentStreak);
            Assert.Equal(2, habits.First(h => h.Id == weekly.Id).CurrentStreak);
            Assert.Equal(2, habits.First(h => h.Id == monthly.Id).CurrentStreak);

            // Database unique constraint check
            await using (var db = await factory.CreateDbContextAsync())
            {
                db.RealisationsHabitudes.Add(new RealisationHabitudeEntity
                {
                    Id = Guid.NewGuid(),
                    HabitudeId = daily.Id,
                    RealiseLe = DateTime.Today
                });
                await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
            }
        }

        [Fact]
        public async Task PersonalGoalService_CalculatesProgressFromCompletedTasks_And_ArchivesWithHistory()
        {
            await using var factory = new SqliteTestDbFactory();
            var userId = await factory.SeedUserAsync();
            var boardSvc = new TaskBoardService(factory);
            var goalSvc = new PersonalGoalService(factory);

            await goalSvc.AddGoalAsync(userId, "Learn C#", "Master EF Core", DateTime.Today.AddDays(10));
            var goal = (await goalSvc.GetGoalsAsync(userId)).Single();

            var board = (await boardSvc.GetBoardsEnsuringDefaultAsync(userId))[0];
            var cols = await boardSvc.GetColumnsWithTasksAsync(userId, board.Id);

            await boardSvc.AddTaskAsync(userId, cols[0].Id, "T1", 1, null, goal.Id);
            await boardSvc.AddTaskAsync(userId, cols[0].Id, "T2", 1, null, goal.Id);
            cols = await boardSvc.GetColumnsWithTasksAsync(userId, board.Id);

            var completedCol = cols.First(c => c.IsCompleted);
            await boardSvc.MoveOrReorderTaskAsync(userId, cols[0].Tasks[0].Id, completedCol.Id);

            goal = (await goalSvc.GetGoalsAsync(userId)).Single();
            Assert.Equal(2, goal.LinkedTasksCount);
            Assert.Equal(1, goal.CompletedTasksCount);
            Assert.Equal(50.0, goal.ProgressPercentage);

            // Delete goal with linked tasks -> should archive instead of destroying history
            await goalSvc.DeleteGoalAsync(userId, goal.Id);
            goal = (await goalSvc.GetGoalsAsync(userId)).Single();
            Assert.Equal((int)PersonalGoalStatus.Archived, goal.Status);
        }

        [Fact]
        public async Task Finance_AccountDeletionWithHistoryArchives_And_TransactionReversalPreservesHistory()
        {
            await using var factory = new SqliteTestDbFactory();
            var userId = await factory.SeedUserAsync();
            var accSvc = new FinanceAccountService(factory);
            var catSvc = new CategoryService(factory);
            var txSvc = new TransactionService(factory);

            var badCurrency = await accSvc.AddAccountAsync(userId, "EUR Account", (int)AccountType.Checking, 100m, "EUR");
            Assert.False(badCurrency.Succeeded);

            Assert.True((await accSvc.AddAccountAsync(userId, "Main TND", (int)AccountType.Checking, 1000m, "TND")).Succeeded);
            var acc = (await accSvc.GetAccountsAsync(userId)).Single();

            await catSvc.AddCategoryAsync(userId, "Food", (int)CategoryType.Expense);
            var cat = (await catSvc.GetCategoriesAsync(userId, (int)CategoryType.Expense)).Single();

            var addTx = await txSvc.AddTransactionAsync(userId, acc.Id, cat.Id, (int)TransactionType.Expense, 200m, "Groceries");
            Assert.True(addTx.Success);

            acc = (await accSvc.GetAccountsAsync(userId)).Single();
            Assert.Equal(800m, acc.CurrentBalance);

            // Deleting account with transactions should archive it, not delete
            var delAcc = await accSvc.DeleteAccountAsync(userId, acc.Id);
            Assert.False(delAcc.Succeeded);
            acc = (await accSvc.GetAccountsAsync(userId)).Single();
            Assert.True(acc.IsArchived);

            // Reversing transaction restores balance to 1000m while preserving history
            var tx = (await txSvc.GetTransactionsAsync(userId)).Single();
            var rev = await txSvc.ReverseTransactionAsync(userId, tx.Id);
            Assert.True(rev.Success);

            acc = (await accSvc.GetAccountsAsync(userId)).Single();
            Assert.Equal(1000m, acc.CurrentBalance);
            Assert.Equal(2, (await txSvc.GetTransactionsAsync(userId)).Count);
        }

        [Fact]
        public async Task BudgetAndPlannedPayment_EnforceValidation_Idempotency_And_UserIsolation()
        {
            await using var factory = new SqliteTestDbFactory();
            var user1 = await factory.SeedUserAsync("u1", "u1@example.com");
            var user2 = await factory.SeedUserAsync("u2", "u2@example.com");

            var accSvc = new FinanceAccountService(factory);
            var catSvc = new CategoryService(factory);
            var bsSvc = new BudgetSavingsService(factory);

            await accSvc.AddAccountAsync(user1, "U1 Account", (int)AccountType.Checking, 500m, "TND");
            var acc1 = (await accSvc.GetAccountsAsync(user1)).Single();

            await catSvc.AddCategoryAsync(user1, "Rent", (int)CategoryType.Expense);
            var cat1 = (await catSvc.GetCategoriesAsync(user1, (int)CategoryType.Expense)).Single();

            // Duplicate category prevention
            var dupCat = await catSvc.AddCategoryAsync(user1, "Rent", (int)CategoryType.Expense);
            Assert.False(dupCat.Added);

            // Budget validation & duplicate period prevention
            var b1 = await bsSvc.AddBudgetAsync(user1, cat1.Id, 400m, DateTime.Today.AddDays(-5), DateTime.Today.AddDays(5));
            Assert.True(b1.Succeeded);
            var bDup = await bsSvc.AddBudgetAsync(user1, cat1.Id, 400m, DateTime.Today, DateTime.Today.AddDays(10));
            Assert.False(bDup.Succeeded);

            // Planned payment confirmation + idempotent retry
            var ppRes = await bsSvc.AddPlannedPaymentAsync(user1, cat1.Id, "Monthly Rent", 300m, DateTime.Today);
            Assert.True(ppRes.Succeeded);
            var pp = (await bsSvc.GetPlannedPaymentsAsync(user1)).Single();

            string idemKey = Guid.NewGuid().ToString("N");
            var c1 = await bsSvc.ConfirmPlannedPaymentAsync(user1, pp.Id, acc1.Id, idemKey);
            Assert.True(c1.Success);

            // Retry with same idempotency key -> idempotent success, no double charge
            var c2 = await bsSvc.ConfirmPlannedPaymentAsync(user1, pp.Id, acc1.Id, idemKey);
            Assert.True(c2.Success);

            acc1 = (await accSvc.GetAccountsAsync(user1)).Single();
            Assert.Equal(200m, acc1.CurrentBalance);

            // User 2 isolation
            Assert.Empty(await bsSvc.GetPlannedPaymentsAsync(user2));
            Assert.Empty(await accSvc.GetAccountsAsync(user2));
        }
    }
}
