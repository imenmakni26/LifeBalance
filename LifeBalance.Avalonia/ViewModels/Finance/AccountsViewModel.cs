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
        }

        public ObservableCollection<FinancialAccountModel> Accounts { get; } = new ObservableCollection<FinancialAccountModel>();

        public string AccountName { get => _accountName; set => SetProperty(ref _accountName, value); }
        public int SelectedAccountType { get => _selectedAccountType; set => SetProperty(ref _selectedAccountType, value); }
        public decimal? InitialBalance { get => _initialBalance; set => SetProperty(ref _initialBalance, value); }
        public string Currency { get => _currency; set => SetProperty(ref _currency, value); }
        public FinancialAccountModel SelectedAccount { get => _selectedAccount; set => SetProperty(ref _selectedAccount, value); }
        public bool HasNoAccounts => Accounts.Count == 0;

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
                var items = await _accountService.GetAccountsAsync(_sessionService.UserId);
                Accounts.Clear();
                foreach (var item in items) Accounts.Add(item);
                RaisePropertyChanged(nameof(HasNoAccounts));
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
    }
}
