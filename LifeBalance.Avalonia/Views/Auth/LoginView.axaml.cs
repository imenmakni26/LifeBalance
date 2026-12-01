using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LifeBalance.Avalonia.Views.Auth
{
    public partial class LoginView : UserControl
    {
        public event EventHandler LoginRequested;
        public event EventHandler RegisterRequested;

        public LoginView()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginRequested?.Invoke(this, EventArgs.Empty);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
