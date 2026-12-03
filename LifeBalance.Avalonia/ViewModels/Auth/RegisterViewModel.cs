using System;
using System.Linq;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Auth
{
    public sealed class RegisterViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private string _userName = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;

        public event EventHandler<UserAccount> RegistrationSucceeded;
        public event EventHandler BackRequested;

        public RegisterViewModel()
            : this(AppServices.Auth)
        {
        }

        public RegisterViewModel(IAuthService authService)
        {
            _authService = authService;
            RegisterCommand = new AsyncRelayCommand(ExecuteRegisterAsync);
            BackCommand = new RelayCommand(() => BackRequested?.Invoke(this, EventArgs.Empty));
        }

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set
            {
                if (SetProperty(ref _password, value))
                {
                    RaisePropertyChanged(nameof(HasPasswordInput));
                    RaisePropertyChanged(nameof(IsLengthValid));
                    RaisePropertyChanged(nameof(IsLowerValid));
                    RaisePropertyChanged(nameof(IsUpperValid));
                    RaisePropertyChanged(nameof(IsDigitValid));
                    RaisePropertyChanged(nameof(IsSymbolValid));
                }
            }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public bool HasPasswordInput => !string.IsNullOrEmpty(Password);

        public bool IsLengthValid =>
            !string.IsNullOrEmpty(Password) && Password.Length >= 9;

        public bool IsLowerValid =>
            !string.IsNullOrEmpty(Password) && Password.Any(char.IsLower);

        public bool IsUpperValid =>
            !string.IsNullOrEmpty(Password) && Password.Any(char.IsUpper);

        public bool IsDigitValid =>
            !string.IsNullOrEmpty(Password) && Password.Any(char.IsDigit);

        public bool IsSymbolValid =>
            !string.IsNullOrEmpty(Password) && Password.Any(c => !char.IsLetterOrDigit(c));

        public AsyncRelayCommand RegisterCommand { get; }
        public RelayCommand BackCommand { get; }

        private async Task ExecuteRegisterAsync()
        {
            ClearStatus();

            if (string.IsNullOrWhiteSpace(UserName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrEmpty(Password) ||
                string.IsNullOrEmpty(ConfirmPassword))
            {
                SetStatus("Veuillez remplir tous les champs obligatoires.", isError: true);
                return;
            }

            if (!PasswordPolicy.IsValidEmail(Email, out var emailError))
            {
                SetStatus(emailError, isError: true);
                return;
            }

            if (!PasswordPolicy.IsValid(Password, out var passwordError))
            {
                SetStatus(passwordError, isError: true);
                return;
            }

            if (Password != ConfirmPassword)
            {
                SetStatus("La confirmation du mot de passe ne correspond pas.", isError: true);
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _authService.RegisterAsync(
                    UserName.Trim(),
                    Email.Trim(),
                    Password,
                    ConfirmPassword);

                if (!result.Success)
                {
                    SetStatus(result.Message, isError: true);
                    return;
                }

                RegistrationSucceeded?.Invoke(this, result.User);
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors de l'inscription : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}