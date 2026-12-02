using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LifeBalance.Avalonia.Views.Auth
{
    public partial class RegisterView : UserControl
    {
        public RegisterView()
        {
            InitializeComponent();
        }

        private void TogglePasswordVisibility_Click(object sender, RoutedEventArgs e)
        {
            PasswordBox.RevealPassword = !PasswordBox.RevealPassword;
        }

        private void ToggleConfirmVisibility_Click(object sender, RoutedEventArgs e)
        {
            ConfirmPasswordBox.RevealPassword = !ConfirmPasswordBox.RevealPassword;
        }
    }
}
