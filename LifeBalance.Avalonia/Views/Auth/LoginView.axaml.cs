using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LifeBalance.Avalonia.Views.Auth
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void TogglePasswordVisibility_Click(object sender, RoutedEventArgs e)
        {
            PasswordBox.RevealPassword = !PasswordBox.RevealPassword;
        }
    }
}
