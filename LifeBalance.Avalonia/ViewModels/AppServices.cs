using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels
{
    /// <summary>
    /// Centralizes application service instances for MVVM ViewModels.
    /// </summary>
    public static class AppServices
    {
        public static ISqlConnectionFactory ConnectionFactory { get; } = new SqlConnectionFactory();
        public static IUserSessionService Session { get; } = new UserSessionService();
        public static IAuthService Auth { get; } = new AuthService(ConnectionFactory);
        public static IDashboardService Dashboard { get; } = new DashboardService(ConnectionFactory);
        public static ITaskBoardService TaskBoards { get; } = new TaskBoardService(ConnectionFactory);
        public static IHabitService Habits { get; } = new HabitService(ConnectionFactory);
        public static IPersonalGoalService PersonalGoals { get; } = new PersonalGoalService(ConnectionFactory);
        public static IFinanceAccountService Accounts { get; } = new FinanceAccountService(ConnectionFactory);
        public static ICategoryService Categories { get; } = new CategoryService(ConnectionFactory);
        public static ITransactionService Transactions { get; } = new TransactionService(ConnectionFactory);
        public static IBudgetSavingsService BudgetSavings { get; } = new BudgetSavingsService(ConnectionFactory);
    }
}
