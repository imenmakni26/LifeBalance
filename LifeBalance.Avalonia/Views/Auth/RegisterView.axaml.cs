using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LifeBalance.Avalonia.Views.Auth
{
    public partial class RegisterView : UserControl
    {
        public event EventHandler RegisterRequested;
        public event EventHandler BackRequested;

        public RegisterView()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
