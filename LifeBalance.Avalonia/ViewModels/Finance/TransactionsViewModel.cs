using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Finance
{
    public sealed class TransactionsViewModel : ViewModelBase
    {
        private readonly ITransactionService _transactionService;
        private readonly IFinanceAccountService _accountService;
        private readonly ICategoryService _categoryService;
        private readonly IUserSessionService _sessionService;

        private FinancialAccountModel _selectedAccount;
        private CategoryModel _selectedCategory;
        private int _selectedType = 1; // 0 = Revenu, 1 = Dépense
        private decimal? _amount = 10m;
        private string _description = string.Empty;
        private FinancialTransactionModel _selectedTransaction;

        // Filters
        private FinancialAccountModel _filterAccount;
        private int _filterTypeIndex; // 0 = Tous, 1 = Revenus, 2 = Dépenses
        private bool _filterCurrentMonthOnly;
        private string _searchText = string.Empty;

        private string _summaryText = string.Empty;

        public TransactionsViewModel()
            : this(AppServices.Transactions, AppServices.Accounts, AppServices.Categories, AppServices.Session)
        {
        }

        public TransactionsViewModel(
            ITransactionService transactionService,
            IFinanceAccountService accountService,
            ICategoryService categoryService,
            IUserSessionService sessionService)
        {
            _transactionService = transactionService;
            _accountService = accountService;
            _categoryService = categoryService;
            _sessionService = sessionService;

            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            AddTransactionCommand = new AsyncRelayCommand(AddTransactionAsync);
            UpdateTransactionCommand = new AsyncRelayCommand(UpdateTransactionAsync);
            DeleteTransactionCommand = new AsyncRelayCommand<FinancialTransactionModel>(DeleteTransactionAsync);
            SelectTransactionCommand = new RelayCommand<FinancialTransactionModel>(SelectTransaction);
            ClearFiltersCommand = new AsyncRelayCommand(ClearFiltersAsync);
        }

        public ObservableCollection<FinancialAccountModel> Accounts { get; } = new ObservableCollection<FinancialAccountModel>();
        public ObservableCollection<CategoryModel> CategoriesForType { get; } = new ObservableCollection<CategoryModel>();
        public ObservableCollection<FinancialTransactionModel> Transactions { get; } = new ObservableCollection<FinancialTransactionModel>();

        public FinancialAccountModel SelectedAccount { get => _selectedAccount; set => SetProperty(ref _selectedAccount, value); }
        public CategoryModel SelectedCategory { get => _selectedCategory; set => SetProperty(ref _selectedCategory, value); }

        public int SelectedType
        {
            get => _selectedType;
            set
            {
                if (SetProperty(ref _selectedType, value))
                    _ = LoadCategoriesForTypeAsync();
            }
        }

        public decimal? Amount { get => _amount; set => SetProperty(ref _amount, value); }
        public string Description { get => _description; set => SetProperty(ref _description, value); }
        public FinancialTransactionModel SelectedTransaction { get => _selectedTransaction; set => SetProperty(ref _selectedTransaction, value); }

        public FinancialAccountModel FilterAccount
        {
            get => _filterAccount;
            set
            {
                if (SetProperty(ref _filterAccount, value))
                    _ = LoadTransactionsOnlyAsync();
            }
        }

        public int FilterTypeIndex
        {
            get => _filterTypeIndex;
            set
            {
                if (SetProperty(ref _filterTypeIndex, value))
                    _ = LoadTransactionsOnlyAsync();
            }
        }

        public bool FilterCurrentMonthOnly
        {
            get => _filterCurrentMonthOnly;
            set
            {
                if (SetProperty(ref _filterCurrentMonthOnly, value))
                    _ = LoadTransactionsOnlyAsync();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    _ = LoadTransactionsOnlyAsync();
            }
        }

        public string SummaryText { get => _summaryText; private set => SetProperty(ref _summaryText, value); }
        public bool HasNoTransactions => Transactions.Count == 0;

        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddTransactionCommand { get; }
        public AsyncRelayCommand UpdateTransactionCommand { get; }
        public AsyncRelayCommand<FinancialTransactionModel> DeleteTransactionCommand { get; }
        public RelayCommand<FinancialTransactionModel> SelectTransactionCommand { get; }
        public AsyncRelayCommand ClearFiltersCommand { get; }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            ClearStatus();
            IsBusy = true;
            try
            {
                Guid? prevAccId = SelectedAccount?.Id;
                var accounts = await _accountService.GetAccountsAsync(_sessionService.UserId, activeOnly: true);
                Accounts.Clear();
                foreach (var a in accounts) Accounts.Add(a);

                SelectedAccount = accounts.FirstOrDefault(a => a.Id == prevAccId) ?? accounts.FirstOrDefault();

                await LoadCategoriesForTypeAsync();
                await LoadTransactionsOnlyAsync();
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement des transactions : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadCategoriesForTypeAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            var cats = await _categoryService.GetCategoriesAsync(_sessionService.UserId, SelectedType);
            CategoriesForType.Clear();
            foreach (var c in cats) CategoriesForType.Add(c);
            SelectedCategory = CategoriesForType.FirstOrDefault();
        }

        private async Task LoadTransactionsOnlyAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            int? typeFilter = FilterTypeIndex switch
            {
                1 => 0,
                2 => 1,
                _ => null
            };
            DateTime? monthFilter = FilterCurrentMonthOnly ? DateTime.Today : null;

            var items = await _transactionService.GetTransactionsAsync(
                _sessionService.UserId,
                FilterAccount?.Id,
                null,
                typeFilter,
                monthFilter);

            string q = SearchText?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(q))
            {
                items = items.Where(t =>
                    (t.Description?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (t.CategoryName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (t.AccountName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }

            Transactions.Clear();
            foreach (var item in items) Transactions.Add(item);

            decimal totalIncome = items.Where(t => t.IsIncome).Sum(t => t.Amount);
            decimal totalExpense = items.Where(t => !t.IsIncome).Sum(t => t.Amount);
            decimal net = totalIncome - totalExpense;
            SummaryText = $"{items.Count} transaction(s) · Revenus +{totalIncome:N3} · Dépenses -{totalExpense:N3} · Net {(net >= 0 ? "+" : "")}{net:N3} TND";
            RaisePropertyChanged(nameof(HasNoTransactions));
        }

        private void SelectTransaction(FinancialTransactionModel trx)
        {
            if (trx == null) return;
            SelectedTransaction = trx;
            Amount = trx.Amount;
            Description = trx.Description;
        }

        private async Task AddTransactionAsync()
        {
            if (SelectedAccount == null || SelectedCategory == null)
            {
                SetStatus("Veuillez sélectionner un compte et une catégorie correspondant au type choisi.", isError: true);
                return;
            }

            ClearStatus();
            var (success, message) = await _transactionService.AddTransactionAsync(
                _sessionService.UserId,
                SelectedAccount.Id,
                SelectedCategory.Id,
                SelectedType,
                Amount ?? 0m,
                Description);

            if (!success)
            {
                SetStatus(message, isError: true);
                return;
            }

            Description = string.Empty;
            SetStatus(message);
            await LoadTransactionsOnlyAsync();
        }

        private async Task UpdateTransactionAsync()
        {
            if (SelectedTransaction == null)
            {
                SetStatus("Sélectionnez une transaction à modifier.", isError: true);
                return;
            }

            await _transactionService.UpdateTransactionAsync(
                _sessionService.UserId,
                SelectedTransaction.Id,
                Amount ?? 0m,
                Description);

            SetStatus("Transaction mise à jour.");
            await LoadTransactionsOnlyAsync();
        }

        private async Task DeleteTransactionAsync(FinancialTransactionModel trx)
        {
            var target = trx ?? SelectedTransaction;
            if (target == null) return;

            await _transactionService.DeleteTransactionAsync(_sessionService.UserId, target.Id);
            if (SelectedTransaction?.Id == target.Id)
            {
                SelectedTransaction = null;
                Description = string.Empty;
            }
            await LoadTransactionsOnlyAsync();
        }

        private async Task ClearFiltersAsync()
        {
            _filterAccount = null;
            _filterTypeIndex = 0;
            _filterCurrentMonthOnly = false;
            _searchText = string.Empty;
            RaisePropertyChanged(nameof(FilterAccount));
            RaisePropertyChanged(nameof(FilterTypeIndex));
            RaisePropertyChanged(nameof(FilterCurrentMonthOnly));
            RaisePropertyChanged(nameof(SearchText));
            await LoadTransactionsOnlyAsync();
        }
    }
}
