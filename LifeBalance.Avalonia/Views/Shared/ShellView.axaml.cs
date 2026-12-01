using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LifeBalance.Avalonia.Views.Dashboard;
using LifeBalance.Avalonia.Views.Finance.Accounts;
using LifeBalance.Avalonia.Views.Finance.Budgets;
using LifeBalance.Avalonia.Views.Finance.Categories;
using LifeBalance.Avalonia.Views.Finance.Transactions;
using LifeBalance.Avalonia.Views.Productivity.Habits;
using LifeBalance.Avalonia.Views.Productivity.Tasks;

namespace LifeBalance.Avalonia.Views.Shared
{
    public partial class ShellView : UserControl
    {
        public event EventHandler LogoutRequested;

        public ShellView()
        {
            InitializeComponent();
            ShowPage(new DashboardView(), DashboardButton);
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
            AccountsButton.Classes.Remove("active");
            TransactionsButton.Classes.Remove("active");
            BudgetsButton.Classes.Remove("active");
            CategoriesButton.Classes.Remove("active");
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new DashboardView(), DashboardButton);
        }

        private void TasksButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new TasksView(), TasksButton);
        }

        private void HabitsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new HabitsView(), HabitsButton);
        }

        private void AccountsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new AccountsView(), AccountsButton);
        }

        private void TransactionsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new TransactionsView(), TransactionsButton);
        }

        private void BudgetsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new BudgetsView(), BudgetsButton);
        }

        private void CategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new CategoriesView(), CategoriesButton);
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LogoutRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
