using System;
using Avalonia.Controls;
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

        private void ShowLogin()
        {
            var login = new LoginView();
            login.LoginRequested += (sender, args) => ShowShell();
            login.RegisterRequested += (sender, args) => ShowRegister();
            RootContent.Content = login;
        }

        private void ShowRegister()
        {
            var register = new RegisterView();
            register.RegisterRequested += (sender, args) => ShowLogin();
            register.BackRequested += (sender, args) => ShowLogin();
            RootContent.Content = register;
        }

        private void ShowShell()
        {
            var shell = new ShellView();
            shell.LogoutRequested += (sender, args) => ShowLogin();
            RootContent.Content = shell;
        }
    }
}
