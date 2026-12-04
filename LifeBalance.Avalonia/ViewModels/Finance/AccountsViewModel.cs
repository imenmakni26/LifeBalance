using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Finance
{
    public sealed class AccountsViewModel : ViewModelBase
    {
        private readonly IFinanceAccountService _accountService;
        private readonly IUserSessionService _sessionService;

        private string _accountName = string.Empty;
        private int _selectedAccountType;
        private decimal? _initialBalance = 0m;
        private string _currency = "TND";
        private FinancialAccountModel _selectedAccount;
        private string _searchText = string.Empty;
        private int _filterTypeIndex;
        private int _filterStatusIndex;
        private System.Collections.Generic.List<FinancialAccountModel> _allAccounts = new System.Collections.Generic.List<FinancialAccountModel>();

        public AccountsViewModel()
            : this(AppServices.Accounts, AppServices.Session)
        {
        }

        public AccountsViewModel(IFinanceAccountService accountService, IUserSessionService sessionService)
        {
            _accountService = accountService;
            _sessionService = sessionService;

            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            AddAccountCommand = new AsyncRelayCommand(AddAccountAsync);
            ToggleArchiveCommand = new AsyncRelayCommand<FinancialAccountModel>(ToggleArchiveAsync);
            DeleteAccountCommand = new AsyncRelayCommand<FinancialAccountModel>(DeleteAccountAsync);
            ClearFiltersCommand = new RelayCommand(ClearFilters);
        }

        public ObservableCollection<FinancialAccountModel> Accounts { get; } = new ObservableCollection<FinancialAccountModel>();

        public string AccountName { get => _accountName; set => SetProperty(ref _accountName, value); }
        public int SelectedAccountType { get => _selectedAccountType; set => SetProperty(ref _selectedAccountType, value); }
        public decimal? InitialBalance { get => _initialBalance; set => SetProperty(ref _initialBalance, value); }
        public string Currency { get => _currency; set => SetProperty(ref _currency, value); }
        public FinancialAccountModel SelectedAccount { get => _selectedAccount; set => SetProperty(ref _selectedAccount, value); }
        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) ApplyFilters(); } }
        public int FilterTypeIndex { get => _filterTypeIndex; set { if (SetProperty(ref _filterTypeIndex, value)) ApplyFilters(); } }
        public int FilterStatusIndex { get => _filterStatusIndex; set { if (SetProperty(ref _filterStatusIndex, value)) ApplyFilters(); } }
        public bool HasNoAccounts => Accounts.Count == 0;

        public RelayCommand ClearFiltersCommand { get; }
        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddAccountCommand { get; }
        public AsyncRelayCommand<FinancialAccountModel> ToggleArchiveCommand { get; }
        public AsyncRelayCommand<FinancialAccountModel> DeleteAccountCommand { get; }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            IsBusy = true;
            try
            {
                _allAccounts = await _accountService.GetAccountsAsync(_sessionService.UserId);
                ApplyFilters();
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement des comptes : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddAccountAsync()
        {
            if (string.IsNullOrWhiteSpace(AccountName))
            {
                SetStatus("Veuillez saisir un nom de compte.", isError: true);
                return;
            }

            ClearStatus();
            await _accountService.AddAccountAsync(
                _sessionService.UserId,
                AccountName,
                SelectedAccountType,
                InitialBalance ?? 0m,
                Currency);

            AccountName = string.Empty;
            InitialBalance = 0m;
            await LoadAsync();
        }

        private async Task ToggleArchiveAsync(FinancialAccountModel account)
        {
            var target = account ?? SelectedAccount;
            if (target == null) return;

            await _accountService.ToggleArchiveAsync(_sessionService.UserId, target.Id);
            await LoadAsync();
        }

        private async Task DeleteAccountAsync(FinancialAccountModel account)
        {
            var target = account ?? SelectedAccount;
            if (target == null) return;

            await _accountService.DeleteAccountAsync(_sessionService.UserId, target.Id);
            await LoadAsync();
        }

        private void ApplyFilters()
        {
            string q = SearchText?.Trim() ?? string.Empty;
            Accounts.Clear();
            foreach (var a in _allAccounts)
            {
                if (!string.IsNullOrEmpty(q) && !(a.Name?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false))
                    continue;
                if (FilterTypeIndex > 0 && a.TypeValue != FilterTypeIndex - 1)
                    continue;
                if (FilterStatusIndex == 1 && a.IsArchived)
                    continue;
                if (FilterStatusIndex == 2 && !a.IsArchived)
                    continue;
                Accounts.Add(a);
            }
            RaisePropertyChanged(nameof(HasNoAccounts));
        }

        private void ClearFilters()
        {
            _searchText = string.Empty;
            _filterTypeIndex = 0;
            _filterStatusIndex = 0;
            RaisePropertyChanged(nameof(SearchText));
            RaisePropertyChanged(nameof(FilterTypeIndex));
            RaisePropertyChanged(nameof(FilterStatusIndex));
            ApplyFilters();
        }
    }
}
