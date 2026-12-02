using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Finance
{
    public sealed class BudgetsViewModel : ViewModelBase
    {
        private readonly IBudgetSavingsService _budgetSavingsService;
        private readonly ICategoryService _categoryService;
        private readonly IUserSessionService _sessionService;

        private CategoryModel _selectedBudgetCategory;
        private decimal? _budgetLimit = 300m;

        private string _savingsGoalName = string.Empty;
        private decimal? _savingsTargetAmount = 1000m;
        private DateTimeOffset? _savingsDeadline;

        private SavingsGoalModel _selectedSavingsGoal;
        private decimal? _contributionAmount = 100m;
        private string _contributionNote = string.Empty;

        public BudgetsViewModel()
            : this(AppServices.BudgetSavings, AppServices.Categories, AppServices.Session)
        {
        }

        public BudgetsViewModel(
            IBudgetSavingsService budgetSavingsService,
            ICategoryService categoryService,
            IUserSessionService sessionService)
        {
            _budgetSavingsService = budgetSavingsService;
            _categoryService = categoryService;
            _sessionService = sessionService;

            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            AddBudgetCommand = new AsyncRelayCommand(AddBudgetAsync);
            DeleteBudgetCommand = new AsyncRelayCommand<BudgetModel>(DeleteBudgetAsync);
            AddSavingsGoalCommand = new AsyncRelayCommand(AddSavingsGoalAsync);
            AddContributionCommand = new AsyncRelayCommand(AddContributionAsync);
            DeleteSavingsGoalCommand = new AsyncRelayCommand<SavingsGoalModel>(DeleteSavingsGoalAsync);
        }

        public ObservableCollection<CategoryModel> ExpenseCategories { get; } = new ObservableCollection<CategoryModel>();
        public ObservableCollection<BudgetModel> Budgets { get; } = new ObservableCollection<BudgetModel>();
        public ObservableCollection<SavingsGoalModel> SavingsGoals { get; } = new ObservableCollection<SavingsGoalModel>();

        public CategoryModel SelectedBudgetCategory { get => _selectedBudgetCategory; set => SetProperty(ref _selectedBudgetCategory, value); }
        public decimal? BudgetLimit { get => _budgetLimit; set => SetProperty(ref _budgetLimit, value); }

        public string SavingsGoalName { get => _savingsGoalName; set => SetProperty(ref _savingsGoalName, value); }
        public decimal? SavingsTargetAmount { get => _savingsTargetAmount; set => SetProperty(ref _savingsTargetAmount, value); }
        public DateTimeOffset? SavingsDeadline { get => _savingsDeadline; set => SetProperty(ref _savingsDeadline, value); }

        public SavingsGoalModel SelectedSavingsGoal { get => _selectedSavingsGoal; set => SetProperty(ref _selectedSavingsGoal, value); }
        public decimal? ContributionAmount { get => _contributionAmount; set => SetProperty(ref _contributionAmount, value); }
        public string ContributionNote { get => _contributionNote; set => SetProperty(ref _contributionNote, value); }

        public bool HasNoBudgets => Budgets.Count == 0;
        public bool HasNoSavingsGoals => SavingsGoals.Count == 0;

        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddBudgetCommand { get; }
        public AsyncRelayCommand<BudgetModel> DeleteBudgetCommand { get; }
        public AsyncRelayCommand AddSavingsGoalCommand { get; }
        public AsyncRelayCommand AddContributionCommand { get; }
        public AsyncRelayCommand<SavingsGoalModel> DeleteSavingsGoalCommand { get; }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            ClearStatus();
            IsBusy = true;
            try
            {
                var cats = await _categoryService.GetCategoriesAsync(_sessionService.UserId, typeFilter: 1);
                ExpenseCategories.Clear();
                ExpenseCategories.Add(new CategoryModel { Id = Guid.Empty, Name = "Global (toutes dépenses)", TypeValue = 1 });
                foreach (var c in cats) ExpenseCategories.Add(c);
                SelectedBudgetCategory ??= ExpenseCategories.FirstOrDefault();

                var budgets = await _budgetSavingsService.GetBudgetsAsync(_sessionService.UserId);
                Budgets.Clear();
                foreach (var b in budgets) Budgets.Add(b);

                var goals = await _budgetSavingsService.GetSavingsGoalsAsync(_sessionService.UserId);
                SavingsGoals.Clear();
                foreach (var g in goals) SavingsGoals.Add(g);
                SelectedSavingsGoal = SavingsGoals.FirstOrDefault(g => g.Id == SelectedSavingsGoal?.Id) ?? SavingsGoals.FirstOrDefault();

                RaisePropertyChanged(nameof(HasNoBudgets));
                RaisePropertyChanged(nameof(HasNoSavingsGoals));
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement des budgets et de l'épargne : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddBudgetAsync()
        {
            if ((BudgetLimit ?? 0m) <= 0)
            {
                SetStatus("Veuillez saisir un montant limite positif.", isError: true);
                return;
            }

            Guid? catId = SelectedBudgetCategory != null && SelectedBudgetCategory.Id != Guid.Empty
                ? SelectedBudgetCategory.Id
                : null;

            DateTime start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime end = start.AddMonths(1).AddDays(-1);

            await _budgetSavingsService.AddBudgetAsync(_sessionService.UserId, catId, BudgetLimit ?? 0m, start, end);
            SetStatus("Budget ajouté pour le mois en cours.");
            await LoadAsync();
        }

        private async Task DeleteBudgetAsync(BudgetModel budget)
        {
            if (budget == null) return;
            await _budgetSavingsService.DeleteBudgetAsync(_sessionService.UserId, budget.Id);
            await LoadAsync();
        }

        private async Task AddSavingsGoalAsync()
        {
            if (string.IsNullOrWhiteSpace(SavingsGoalName) || (SavingsTargetAmount ?? 0m) <= 0)
            {
                SetStatus("Veuillez saisir un nom et un montant cible positif.", isError: true);
                return;
            }

            await _budgetSavingsService.AddSavingsGoalAsync(
                _sessionService.UserId,
                SavingsGoalName,
                SavingsTargetAmount ?? 0m,
                SavingsDeadline?.DateTime);

            SavingsGoalName = string.Empty;
            SavingsDeadline = null;
            SetStatus("Objectif d'épargne ajouté.");
            await LoadAsync();
        }

        private async Task AddContributionAsync()
        {
            if (SelectedSavingsGoal == null)
            {
                SetStatus("Sélectionnez un objectif d'épargne.", isError: true);
                return;
            }

            if ((ContributionAmount ?? 0m) <= 0)
            {
                SetStatus("Le montant de la contribution doit être positif.", isError: true);
                return;
            }

            await _budgetSavingsService.AddContributionAsync(
                _sessionService.UserId,
                SelectedSavingsGoal.Id,
                ContributionAmount ?? 0m,
                ContributionNote);

            ContributionNote = string.Empty;
            SetStatus("Contribution enregistrée.");
            await LoadAsync();
        }

        private async Task DeleteSavingsGoalAsync(SavingsGoalModel goal)
        {
            if (goal == null) return;
            await _budgetSavingsService.DeleteSavingsGoalAsync(_sessionService.UserId, goal.Id);
            await LoadAsync();
        }
    }
}
