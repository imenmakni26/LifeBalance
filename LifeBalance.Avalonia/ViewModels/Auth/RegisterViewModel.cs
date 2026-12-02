using System;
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
            set => SetProperty(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public AsyncRelayCommand RegisterCommand { get; }
        public RelayCommand BackCommand { get; }

        private async Task ExecuteRegisterAsync()
        {
            ClearStatus();
            IsBusy = true;
            try
            {
                var result = await _authService.RegisterAsync(UserName, Email, Password, ConfirmPassword);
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
