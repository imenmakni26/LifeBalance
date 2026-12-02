using System;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Auth
{
    public sealed class LoginViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly IUserSessionService _sessionService;
        private string _identifier = string.Empty;
        private string _password = string.Empty;

        public event EventHandler LoginSucceeded;
        public event EventHandler RegisterRequested;

        public LoginViewModel()
            : this(AppServices.Auth, AppServices.Session)
        {
        }

        public LoginViewModel(IAuthService authService, IUserSessionService sessionService)
        {
            _authService = authService;
            _sessionService = sessionService;

            LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync);
            GoToRegisterCommand = new RelayCommand(() => RegisterRequested?.Invoke(this, EventArgs.Empty));
        }

        public string Identifier
        {
            get => _identifier;
            set => SetProperty(ref _identifier, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public AsyncRelayCommand LoginCommand { get; }
        public RelayCommand GoToRegisterCommand { get; }

        public void SetRegistrationBanner(string userName, string message)
        {
            Identifier = userName ?? string.Empty;
            Password = string.Empty;
            SetStatus(message, isError: false);
        }

        private async Task ExecuteLoginAsync()
        {
            ClearStatus();
            IsBusy = true;
            try
            {
                var result = await _authService.LoginAsync(Identifier, Password);
                if (!result.Success)
                {
                    SetStatus(result.Message, isError: true);
                    return;
                }

                _sessionService.OpenSession(result.User);
                LoginSucceeded?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                SetStatus("Erreur de connexion : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
