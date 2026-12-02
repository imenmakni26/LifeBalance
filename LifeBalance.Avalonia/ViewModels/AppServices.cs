using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels
{
    /// <summary>
    /// Centralizes application service instances for MVVM ViewModels.
    /// </summary>
    public static class AppServices
    {
        public static ILifeBalanceDbContextFactory DbFactory { get; } = new LifeBalanceDbContextFactory();
        public static IUserSessionService Session { get; } = new UserSessionService();
        public static IAuthService Auth { get; } = new AuthService(DbFactory);
        public static IDashboardService Dashboard { get; } = new DashboardService(DbFactory);
        public static ITaskBoardService TaskBoards { get; } = new TaskBoardService(DbFactory);
        public static IHabitService Habits { get; } = new HabitService(DbFactory);
        public static IPersonalGoalService PersonalGoals { get; } = new PersonalGoalService(DbFactory);
        public static IFinanceAccountService Accounts { get; } = new FinanceAccountService(DbFactory);
        public static ICategoryService Categories { get; } = new CategoryService(DbFactory);
        public static ITransactionService Transactions { get; } = new TransactionService(DbFactory);
        public static IBudgetSavingsService BudgetSavings { get; } = new BudgetSavingsService(DbFactory);
    }
}
