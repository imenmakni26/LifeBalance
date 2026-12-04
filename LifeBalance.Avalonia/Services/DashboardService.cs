using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using Microsoft.EntityFrameworkCore;

namespace LifeBalance.Avalonia.Services
{
    public interface IDashboardService
    {
        Task<DashboardSummaryModel> GetSummaryAsync(Guid userId, CancellationToken ct = default);
    }

    public sealed class DashboardService : IDashboardService
    {
        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public DashboardService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<DashboardSummaryModel> GetSummaryAsync(Guid userId, CancellationToken ct = default)
        {
            var summary = new DashboardSummaryModel();
            DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            summary.ActiveTasksCount = await db.Taches.AsNoTracking()
                .CountAsync(t => t.ColonneTaches.TableauTaches.UtilisateurId == userId && t.DateCompletion == null, ct);

            DateTime today = DateTime.Today;
            DateTime next7Days = today.AddDays(7);

            summary.OverdueTasksCount = await db.Taches.AsNoTracking()
                .CountAsync(t => t.ColonneTaches.TableauTaches.UtilisateurId == userId &&
                                 !t.ColonneTaches.EstTerminee &&
                                 t.DateEcheance.HasValue &&
                                 t.DateEcheance.Value.Date < today, ct);

            summary.UpcomingTasksCount = await db.Taches.AsNoTracking()
                .CountAsync(t => t.ColonneTaches.TableauTaches.UtilisateurId == userId &&
                                 !t.ColonneTaches.EstTerminee &&
                                 t.DateEcheance.HasValue &&
                                 t.DateEcheance.Value.Date >= today &&
                                 t.DateEcheance.Value.Date <= next7Days, ct);

            summary.ActiveHabitsCount = await db.Habitudes.AsNoTracking()
                .CountAsync(h => h.UtilisateurId == userId && h.EstActive, ct);

            var activeAccounts = await db.ComptesFinanciers.AsNoTracking()
                .Where(c => c.UtilisateurId == userId && !c.EstArchive && c.Devise == "TND")
                .Select(c => new
                {
                    c.SoldeInitial,
                    NetTransactions = c.TransactionsFinancieres
                        .Select(tr => tr.Type == 0 ? tr.Montant : -tr.Montant)
                        .Sum()
                })
                .ToListAsync(ct);

            summary.ActiveAccountsCount = activeAccounts.Count;
            summary.TotalBalance = activeAccounts.Sum(a => a.SoldeInitial + a.NetTransactions);

            var monthlyStats = await db.TransactionsFinancieres.AsNoTracking()
                .Where(tr => tr.CompteFinancier.UtilisateurId == userId &&
                             tr.DateTransaction >= monthStart &&
                             tr.DateTransaction <= monthEnd)
                .GroupBy(tr => tr.Type)
                .Select(g => new { Type = g.Key, Count = g.Count(), Total = g.Sum(x => x.Montant) })
                .ToListAsync(ct);

            foreach (var stat in monthlyStats)
            {
                if (stat.Type == 0)
                {
                    summary.MonthlyIncomeCount = stat.Count;
                    summary.MonthlyIncome = stat.Total;
                }
                else
                {
                    summary.MonthlyExpenseCount = stat.Count;
                    summary.MonthlyExpense = stat.Total;
                }
            }

            summary.ActiveSavingsGoalsCount = await db.ObjectifsEpargne.AsNoTracking()
                .CountAsync(o => o.UtilisateurId == userId && o.Statut == 0, ct);

            summary.TotalSavings = await db.ContributionsEpargne.AsNoTracking()
                .Where(ce => ce.ObjectifEpargne.UtilisateurId == userId)
                .Select(ce => (decimal?)ce.Montant)
                .SumAsync(ct) ?? 0m;

            var budgets = await db.Budgets.AsNoTracking()
                .Where(b => b.UtilisateurId == userId && b.DateDebut <= today && b.DateFin >= today)
                .OrderByDescending(b => b.DateDebut)
                .Select(b => new
                {
                    b.Id,
                    b.CategorieId,
                    CategoryName = b.Categorie != null ? b.Categorie.Nom : "Global",
                    b.MontantLimite,
                    b.DateDebut,
                    b.DateFin
                })
                .ToListAsync(ct);

            if (budgets.Count > 0)
            {
                DateTime minStart = budgets.Min(b => b.DateDebut);
                DateTime maxEnd = budgets.Max(b => b.DateFin);

                var expenseAggregates = await db.TransactionsFinancieres.AsNoTracking()
                    .Where(tr => tr.CompteFinancier.UtilisateurId == userId &&
                                 tr.Type == 1 &&
                                 tr.DateTransaction >= minStart &&
                                 tr.DateTransaction <= maxEnd)
                    .GroupBy(tr => new { tr.CategorieId, tr.DateTransaction })
                    .Select(g => new { g.Key.CategorieId, g.Key.DateTransaction, Total = g.Sum(x => x.Montant) })
                    .ToListAsync(ct);

                foreach (var b in budgets)
                {
                    decimal consumed = expenseAggregates
                        .Where(a => a.DateTransaction >= b.DateDebut &&
                                    a.DateTransaction <= b.DateFin &&
                                    (!b.CategorieId.HasValue || a.CategorieId == b.CategorieId.Value))
                        .Sum(a => a.Total);

                    summary.CurrentBudgets.Add(new BudgetModel
                    {
                        Id = b.Id,
                        CategoryId = b.CategorieId,
                        CategoryName = b.CategoryName,
                        AmountLimit = b.MontantLimite,
                        StartDate = b.DateDebut,
                        EndDate = b.DateFin,
                        Consumed = consumed
                    });
                }
            }
            summary.ActiveBudgetsCount = summary.CurrentBudgets.Count;

            summary.SavingsGoals = await db.ObjectifsEpargne.AsNoTracking()
                .Where(o => o.UtilisateurId == userId)
                .OrderByDescending(o => o.DateCreation)
                .Select(o => new SavingsGoalModel
                {
                    Id = o.Id,
                    Name = o.Nom,
                    Description = o.Description,
                    TargetAmount = o.MontantCible,
                    Deadline = o.DateLimite,
                    CreatedAt = o.DateCreation,
                    Status = o.Statut,
                    AccumulatedAmount = o.ContributionsEpargne.Select(ce => (decimal?)ce.Montant).Sum() ?? 0m
                })
                .ToListAsync(ct);

            summary.RecentTasks = await db.Taches.AsNoTracking()
                .Where(t => t.ColonneTaches.TableauTaches.UtilisateurId == userId)
                .OrderByDescending(t => t.DateCreation)
                .Take(10)
                .Select(t => new TaskItemModel
                {
                    Id = t.Id,
                    ColumnId = t.ColonneId,
                    ColumnName = t.ColonneTaches.Nom,
                    Title = t.Titre,
                    Priority = t.Priorite,
                    DueDate = t.DateEcheance,
                    CreatedAt = t.DateCreation,
                    CompletedAt = t.DateCompletion
                })
                .ToListAsync(ct);

            summary.RecentTransactions = await db.TransactionsFinancieres.AsNoTracking()
                .Where(tr => tr.CompteFinancier.UtilisateurId == userId)
                .OrderByDescending(tr => tr.DateTransaction)
                .ThenByDescending(tr => tr.DateCreation)
                .Take(5)
                .Select(tr => new FinancialTransactionModel
                {
                    Id = tr.Id,
                    AccountId = tr.CompteFinancierId,
                    AccountName = tr.CompteFinancier.Nom,
                    CategoryId = tr.CategorieId,
                    CategoryName = tr.Categorie.Nom,
                    TypeValue = tr.Type,
                    Amount = tr.Montant,
                    Description = tr.Description,
                    TransactionDate = tr.DateTransaction,
                    CreatedAt = tr.DateCreation
                })
                .ToListAsync(ct);

            summary.UpcomingPayments = await db.PaiementsPlanifies.AsNoTracking()
                .Where(pp => pp.UtilisateurId == userId && pp.Statut == 0)
                .OrderBy(pp => pp.DateEcheance)
                .Take(4)
                .Select(pp => new PlannedPaymentModel
                {
                    Id = pp.Id,
                    CategoryId = pp.CategorieId,
                    CategoryName = pp.Categorie.Nom,
                    Name = pp.Nom,
                    Amount = pp.Montant,
                    DueDate = pp.DateEcheance,
                    Status = pp.Statut,
                    TransactionId = pp.TransactionId
                })
                .ToListAsync(ct);

            return summary;
        }
    }
}
