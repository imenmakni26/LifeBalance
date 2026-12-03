using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LifeBalance.Avalonia.Views.Profile
{
    public partial class ProfileView : UserControl
    {
        public ProfileView()
        {
            InitializeComponent();
        }

        private void ToggleNewPasswordVisibility_Click(object sender, RoutedEventArgs e)
        {
            NewPasswordBox.RevealPassword = !NewPasswordBox.RevealPassword;
        }

        private void ToggleConfirmPasswordVisibility_Click(object sender, RoutedEventArgs e)
        {
            ConfirmPasswordBox.RevealPassword = !ConfirmPasswordBox.RevealPassword;
        }
    }
}