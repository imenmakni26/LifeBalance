using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Finance
{
    public sealed class PlannedPaymentsViewModel : ViewModelBase
    {
        private readonly IBudgetSavingsService _budgetSavingsService;
        private readonly ICategoryService _categoryService;
        private readonly IFinanceAccountService _accountService;
        private readonly IUserSessionService _sessionService;

        private string _paymentName = string.Empty;
        private decimal? _amount = 50m;
        private DateTimeOffset? _dueDate = DateTimeOffset.Now;
        private CategoryModel _selectedCategory;
        private FinancialAccountModel _confirmationAccount;

        public PlannedPaymentsViewModel()
            : this(AppServices.BudgetSavings, AppServices.Categories, AppServices.Accounts, AppServices.Session)
        {
        }

        public PlannedPaymentsViewModel(
            IBudgetSavingsService budgetSavingsService,
            ICategoryService categoryService,
            IFinanceAccountService accountService,
            IUserSessionService sessionService)
        {
            _budgetSavingsService = budgetSavingsService;
            _categoryService = categoryService;
            _accountService = accountService;
            _sessionService = sessionService;

            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            AddPaymentCommand = new AsyncRelayCommand(AddPaymentAsync);
            ConfirmPaymentCommand = new AsyncRelayCommand<PlannedPaymentModel>(ConfirmPaymentAsync);
            CancelPaymentCommand = new AsyncRelayCommand<PlannedPaymentModel>(CancelPaymentAsync);
        }

        public ObservableCollection<CategoryModel> ExpenseCategories { get; } = new ObservableCollection<CategoryModel>();
        public ObservableCollection<FinancialAccountModel> ActiveAccounts { get; } = new ObservableCollection<FinancialAccountModel>();
        public ObservableCollection<PlannedPaymentModel> PlannedItems { get; } = new ObservableCollection<PlannedPaymentModel>();
        public ObservableCollection<PlannedPaymentModel> PaidItems { get; } = new ObservableCollection<PlannedPaymentModel>();
        public ObservableCollection<PlannedPaymentModel> CancelledItems { get; } = new ObservableCollection<PlannedPaymentModel>();

        public string PaymentName { get => _paymentName; set => SetProperty(ref _paymentName, value); }
        public decimal? Amount { get => _amount; set => SetProperty(ref _amount, value); }
        public DateTimeOffset? DueDate { get => _dueDate; set => SetProperty(ref _dueDate, value); }
        public CategoryModel SelectedCategory { get => _selectedCategory; set => SetProperty(ref _selectedCategory, value); }
        public FinancialAccountModel ConfirmationAccount { get => _confirmationAccount; set => SetProperty(ref _confirmationAccount, value); }

        public int PlannedCount => PlannedItems.Count;
        public int PaidCount => PaidItems.Count;
        public int CancelledCount => CancelledItems.Count;

        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddPaymentCommand { get; }
        public AsyncRelayCommand<PlannedPaymentModel> ConfirmPaymentCommand { get; }
        public AsyncRelayCommand<PlannedPaymentModel> CancelPaymentCommand { get; }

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
                foreach (var c in cats) ExpenseCategories.Add(c);
                SelectedCategory ??= ExpenseCategories.FirstOrDefault();

                var accounts = await _accountService.GetAccountsAsync(_sessionService.UserId, activeOnly: true);
                ActiveAccounts.Clear();
                foreach (var a in accounts) ActiveAccounts.Add(a);
                ConfirmationAccount ??= ActiveAccounts.FirstOrDefault();

                var payments = await _budgetSavingsService.GetPlannedPaymentsAsync(_sessionService.UserId);
                PlannedItems.Clear();
                PaidItems.Clear();
                CancelledItems.Clear();

                foreach (var p in payments)
                {
                    if (p.IsPlanned) PlannedItems.Add(p);
                    else if (p.IsPaid) PaidItems.Add(p);
                    else CancelledItems.Add(p);
                }

                RaisePropertyChanged(nameof(PlannedCount));
                RaisePropertyChanged(nameof(PaidCount));
                RaisePropertyChanged(nameof(CancelledCount));
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement des paiements planifiés : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddPaymentAsync()
        {
            if (SelectedCategory == null)
            {
                SetStatus("Veuillez créer ou sélectionner une catégorie de dépense.", isError: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(PaymentName) || (Amount ?? 0m) <= 0)
            {
                SetStatus("Veuillez saisir un libellé et un montant positif.", isError: true);
                return;
            }

            ClearStatus();
            await _budgetSavingsService.AddPlannedPaymentAsync(
                _sessionService.UserId,
                SelectedCategory.Id,
                PaymentName,
                Amount ?? 0m,
                (DueDate ?? DateTimeOffset.Now).DateTime);

            PaymentName = string.Empty;
            SetStatus("Paiement planifié ajouté.");
            await LoadAsync();
        }

        private async Task ConfirmPaymentAsync(PlannedPaymentModel payment)
        {
            if (payment == null) return;
            if (ConfirmationAccount == null)
            {
                SetStatus("Sélectionnez le compte à débiter avant de confirmer le paiement.", isError: true);
                return;
            }

            ClearStatus();
            string idempotencyKey = Guid.NewGuid().ToString("N");
            var (success, message) = await _budgetSavingsService.ConfirmPlannedPaymentAsync(
                _sessionService.UserId,
                payment.Id,
                ConfirmationAccount.Id,
                idempotencyKey);

            SetStatus(message, isError: !success);
            await LoadAsync();
        }

        private async Task CancelPaymentAsync(PlannedPaymentModel payment)
        {
            if (payment == null) return;
            await _budgetSavingsService.CancelPlannedPaymentAsync(_sessionService.UserId, payment.Id);
            await LoadAsync();
        }
    }
}
