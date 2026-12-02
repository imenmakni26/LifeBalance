using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Dashboard
{
    public sealed class DashboardViewModel : ViewModelBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly IUserSessionService _sessionService;

        private string _greetingTitle = "Vue d'ensemble";
        private string _monthSubtitle = string.Empty;
        private string _activeTasksValue = "0";
        private string _activeHabitsValue = "0";
        private string _totalBalanceValue = "0,000 TND";
        private string _activeAccountsDetail = "0 compte actif";
        private string _monthlyIncomeValue = "+0,000 TND";
        private string _monthlyIncomeDetail = "0 transaction";
        private string _monthlyExpenseValue = "-0,000 TND";
        private string _monthlyExpenseDetail = "0 transaction";
        private string _totalSavingsValue = "0,000 TND";
        private string _activeSavingsDetail = "0 objectif actif";
        private string _activeBudgetsValue = "0";

        public DashboardViewModel()
            : this(AppServices.Dashboard, AppServices.Session)
        {
        }

        public DashboardViewModel(IDashboardService dashboardService, IUserSessionService sessionService)
        {
            _dashboardService = dashboardService;
            _sessionService = sessionService;
            _monthSubtitle = $"{DateTime.Today:MMMM yyyy} · devise TND";
            RefreshCommand = new AsyncRelayCommand(LoadAsync);
        }

        public string GreetingTitle
        {
            get => _greetingTitle;
            private set => SetProperty(ref _greetingTitle, value);
        }

        public string MonthSubtitle
        {
            get => _monthSubtitle;
            private set => SetProperty(ref _monthSubtitle, value);
        }

        public string ActiveTasksValue
        {
            get => _activeTasksValue;
            private set => SetProperty(ref _activeTasksValue, value);
        }

        public string ActiveHabitsValue
        {
            get => _activeHabitsValue;
            private set => SetProperty(ref _activeHabitsValue, value);
        }

        public string TotalBalanceValue
        {
            get => _totalBalanceValue;
            private set => SetProperty(ref _totalBalanceValue, value);
        }

        public string ActiveAccountsDetail
        {
            get => _activeAccountsDetail;
            private set => SetProperty(ref _activeAccountsDetail, value);
        }

        public string MonthlyIncomeValue
        {
            get => _monthlyIncomeValue;
            private set => SetProperty(ref _monthlyIncomeValue, value);
        }

        public string MonthlyIncomeDetail
        {
            get => _monthlyIncomeDetail;
            private set => SetProperty(ref _monthlyIncomeDetail, value);
        }

        public string MonthlyExpenseValue
        {
            get => _monthlyExpenseValue;
            private set => SetProperty(ref _monthlyExpenseValue, value);
        }

        public string MonthlyExpenseDetail
        {
            get => _monthlyExpenseDetail;
            private set => SetProperty(ref _monthlyExpenseDetail, value);
        }

        public string TotalSavingsValue
        {
            get => _totalSavingsValue;
            private set => SetProperty(ref _totalSavingsValue, value);
        }

        public string ActiveSavingsDetail
        {
            get => _activeSavingsDetail;
            private set => SetProperty(ref _activeSavingsDetail, value);
        }

        public string ActiveBudgetsValue
        {
            get => _activeBudgetsValue;
            private set => SetProperty(ref _activeBudgetsValue, value);
        }

        public ObservableCollection<BudgetModel> CurrentBudgets { get; } = new ObservableCollection<BudgetModel>();
        public ObservableCollection<SavingsGoalModel> SavingsGoals { get; } = new ObservableCollection<SavingsGoalModel>();
        public ObservableCollection<TaskItemModel> RecentTasks { get; } = new ObservableCollection<TaskItemModel>();
        public ObservableCollection<FinancialTransactionModel> RecentTransactions { get; } = new ObservableCollection<FinancialTransactionModel>();
        public ObservableCollection<PlannedPaymentModel> UpcomingPayments { get; } = new ObservableCollection<PlannedPaymentModel>();

        public bool HasNoBudgets => CurrentBudgets.Count == 0;
        public bool HasNoSavings => SavingsGoals.Count == 0;
        public bool HasNoTasks => RecentTasks.Count == 0;
        public bool HasNoTransactions => RecentTransactions.Count == 0;

        public AsyncRelayCommand RefreshCommand { get; }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            ClearStatus();
            IsBusy = true;
            try
            {
                GreetingTitle = $"Vue d'ensemble — {_sessionService.DisplayName}";
                var summary = await _dashboardService.GetSummaryAsync(_sessionService.UserId);

                ActiveTasksValue = summary.ActiveTasksCount.ToString();
                ActiveHabitsValue = summary.ActiveHabitsCount.ToString();
                TotalBalanceValue = $"{summary.TotalBalance:N3} TND";
                ActiveAccountsDetail = $"{summary.ActiveAccountsCount} compte{(summary.ActiveAccountsCount > 1 ? "s" : "")} actif{(summary.ActiveAccountsCount > 1 ? "s" : "")}";

                MonthlyIncomeValue = $"+{summary.MonthlyIncome:N3} TND";
                MonthlyIncomeDetail = $"{summary.MonthlyIncomeCount} transaction{(summary.MonthlyIncomeCount > 1 ? "s" : "")}";

                MonthlyExpenseValue = $"-{summary.MonthlyExpense:N3} TND";
                MonthlyExpenseDetail = $"{summary.MonthlyExpenseCount} transaction{(summary.MonthlyExpenseCount > 1 ? "s" : "")}";

                TotalSavingsValue = $"{summary.TotalSavings:N3} TND";
                ActiveSavingsDetail = $"{summary.ActiveSavingsGoalsCount} objectif{(summary.ActiveSavingsGoalsCount > 1 ? "s" : "")} actif{(summary.ActiveSavingsGoalsCount > 1 ? "s" : "")}";
                ActiveBudgetsValue = summary.ActiveBudgetsCount.ToString();

                CurrentBudgets.Clear();
                foreach (var b in summary.CurrentBudgets) CurrentBudgets.Add(b);

                SavingsGoals.Clear();
                foreach (var s in summary.SavingsGoals) SavingsGoals.Add(s);

                RecentTasks.Clear();
                foreach (var t in summary.RecentTasks) RecentTasks.Add(t);

                RecentTransactions.Clear();
                foreach (var tr in summary.RecentTransactions) RecentTransactions.Add(tr);

                UpcomingPayments.Clear();
                foreach (var pp in summary.UpcomingPayments) UpcomingPayments.Add(pp);

                RaisePropertyChanged(nameof(HasNoBudgets));
                RaisePropertyChanged(nameof(HasNoSavings));
                RaisePropertyChanged(nameof(HasNoTasks));
                RaisePropertyChanged(nameof(HasNoTransactions));
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement du tableau de bord : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
