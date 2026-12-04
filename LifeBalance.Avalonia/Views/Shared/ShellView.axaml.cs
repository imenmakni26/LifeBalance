using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LifeBalance.Avalonia.ViewModels;
using LifeBalance.Avalonia.ViewModels.Auth;
using LifeBalance.Avalonia.ViewModels.Dashboard;
using LifeBalance.Avalonia.ViewModels.Finance;
using LifeBalance.Avalonia.ViewModels.Productivity;
using LifeBalance.Avalonia.Views.Dashboard;
using LifeBalance.Avalonia.Views.Finance.Accounts;
using LifeBalance.Avalonia.Views.Finance.Budgets;
using LifeBalance.Avalonia.Views.Finance.Categories;
using LifeBalance.Avalonia.Views.Finance.PlannedPayments;
using LifeBalance.Avalonia.Views.Finance.Transactions;
using LifeBalance.Avalonia.Views.Productivity.Goals;
using LifeBalance.Avalonia.Views.Productivity.Habits;
using LifeBalance.Avalonia.Views.Productivity.Tasks;
using LifeBalance.Avalonia.Views.Profile;

namespace LifeBalance.Avalonia.Views.Shared
{
    public partial class ShellView : UserControl
    {
        public event EventHandler LogoutRequested;

        public ShellView()
        {
            InitializeComponent();
            UpdateUserBadge();
            ShowDashboard();
        }

        private void ShowTasks()
        {
            var vm = new TasksViewModel();
            ShowPage(new TasksView { DataContext = vm }, TasksButton);
            _ = vm.LoadAsync();
        }

        private void UpdateUserBadge()
        {
            string name = AppServices.Session.DisplayName;
            UserNameText.Text = name;
            UserEmailText.Text = AppServices.Session.Email;
            UserInitialsText.Text = string.IsNullOrWhiteSpace(name) ? "U" : name.Substring(0, 1).ToUpperInvariant();
        }

        private void ShowPage(UserControl page, Button activeButton)
        {
            PageContent.Content = page;
            ClearActiveNavigation();
            activeButton.Classes.Add("active");
        }

        private void ClearActiveNavigation()
        {
            DashboardButton.Classes.Remove("active");
            TasksButton.Classes.Remove("active");
            HabitsButton.Classes.Remove("active");
            GoalsButton.Classes.Remove("active");
            AccountsButton.Classes.Remove("active");
            TransactionsButton.Classes.Remove("active");
            PlannedPaymentsButton.Classes.Remove("active");
            BudgetsButton.Classes.Remove("active");
            CategoriesButton.Classes.Remove("active");
            ProfileButton.Classes.Remove("active");
        }

        private void ShowDashboard()
        {
            var vm = new DashboardViewModel();
            ShowPage(new DashboardView { DataContext = vm }, DashboardButton);
            _ = vm.LoadAsync();
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e) => ShowDashboard();

        private void TasksButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new TasksViewModel();
            ShowPage(new TasksView { DataContext = vm }, TasksButton);
            _ = vm.LoadAsync();
        }

        private void HabitsButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new HabitsViewModel();
            ShowPage(new HabitsView { DataContext = vm }, HabitsButton);
            _ = vm.LoadAsync();
        }

        private void GoalsButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new PersonalGoalsViewModel();
            ShowPage(new PersonalGoalsView { DataContext = vm }, GoalsButton);
            _ = vm.LoadAsync();
        }

        private void AccountsButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new AccountsViewModel();
            ShowPage(new AccountsView { DataContext = vm }, AccountsButton);
            _ = vm.LoadAsync();
        }

        private void TransactionsButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new TransactionsViewModel();
            ShowPage(new TransactionsView { DataContext = vm }, TransactionsButton);
            _ = vm.LoadAsync();
        }

        private void PlannedPaymentsButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new PlannedPaymentsViewModel();
            ShowPage(new PlannedPaymentsView { DataContext = vm }, PlannedPaymentsButton);
            _ = vm.LoadAsync();
        }

        private void BudgetsButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new BudgetsViewModel();
            ShowPage(new BudgetsView { DataContext = vm }, BudgetsButton);
            _ = vm.LoadAsync();
        }

        private void CategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new CategoriesViewModel();
            ShowPage(new CategoriesView { DataContext = vm }, CategoriesButton);
            _ = vm.LoadAsync();
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = new ProfileViewModel();
            vm.ProfileUpdated += (_, _) => UpdateUserBadge();
            ShowPage(new ProfileView { DataContext = vm }, ProfileButton);
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LogoutConfirmOverlay.IsVisible = true;
        }

        private void CancelLogout_Click(object sender, RoutedEventArgs e)
        {
            LogoutConfirmOverlay.IsVisible = false;
        }

        private void ConfirmLogout_Click(object sender, RoutedEventArgs e)
        {
            LogoutConfirmOverlay.IsVisible = false;
            LogoutRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
