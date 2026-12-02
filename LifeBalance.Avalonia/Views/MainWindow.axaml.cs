using Avalonia.Controls;
using LifeBalance.Avalonia.ViewModels;
using LifeBalance.Avalonia.ViewModels.Auth;
using LifeBalance.Avalonia.Views.Auth;
using LifeBalance.Avalonia.Views.Shared;

namespace LifeBalance.Avalonia.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowLogin();
        }

        private void ShowLogin(string prefillUserName = null, string statusBanner = null)
        {
            Title = "LifeBalance - Connexion";
            var vm = new LoginViewModel();
            if (!string.IsNullOrWhiteSpace(statusBanner))
                vm.SetRegistrationBanner(prefillUserName, statusBanner);

            vm.LoginSucceeded += (_, _) => ShowShell();
            vm.RegisterRequested += (_, _) => ShowRegister();

            var login = new LoginView { DataContext = vm };
            RootContent.Content = login;
        }

        private void ShowRegister()
        {
            Title = "LifeBalance - Inscription";
            var vm = new RegisterViewModel();
            vm.RegistrationSucceeded += (_, user) =>
                ShowLogin(user.UserName, "Compte créé avec succès. Vous pouvez maintenant vous connecter.");
            vm.BackRequested += (_, _) => ShowLogin();

            var register = new RegisterView { DataContext = vm };
            RootContent.Content = register;
        }

        private void ShowShell()
        {
            Title = "LifeBalance";
            var shell = new ShellView();
            shell.LogoutRequested += (_, _) =>
            {
                AppServices.Session.CloseSession();
                ShowLogin();
            };
            RootContent.Content = shell;
        }
    }
}
