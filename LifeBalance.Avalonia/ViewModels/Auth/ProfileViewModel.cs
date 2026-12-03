using System;
using System.Linq;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Auth
{
    public sealed class ProfileViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly IUserSessionService _sessionService;

        private string _userName = string.Empty;
        private string _email = string.Empty;
        private string _newPassword = string.Empty;
        private string _confirmPassword = string.Empty;

        public event EventHandler ProfileUpdated;

        public ProfileViewModel()
            : this(AppServices.Auth, AppServices.Session)
        {
        }

        public ProfileViewModel(IAuthService authService, IUserSessionService sessionService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _sessionService = sessionService ?? throw new ArgumentNullException(nameof(sessionService));

            _userName = _sessionService.CurrentUser?.UserName ?? string.Empty;
            _email = _sessionService.CurrentUser?.Email ?? string.Empty;

            SaveCommand = new AsyncRelayCommand(SaveAsync);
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

        public string NewPassword
        {
            get => _newPassword;
            set
            {
                if (SetProperty(ref _newPassword, value))
                {
                    RaisePropertyChanged(nameof(HasNewPasswordInput));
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

        public bool HasNewPasswordInput => !string.IsNullOrEmpty(NewPassword);

        public bool IsLengthValid =>
            !string.IsNullOrEmpty(NewPassword) && NewPassword.Length >= 9;

        public bool IsLowerValid =>
            !string.IsNullOrEmpty(NewPassword) && NewPassword.Any(char.IsLower);

        public bool IsUpperValid =>
            !string.IsNullOrEmpty(NewPassword) && NewPassword.Any(char.IsUpper);

        public bool IsDigitValid =>
            !string.IsNullOrEmpty(NewPassword) && NewPassword.Any(char.IsDigit);

        public bool IsSymbolValid =>
            !string.IsNullOrEmpty(NewPassword) && NewPassword.Any(c => !char.IsLetterOrDigit(c));

        public AsyncRelayCommand SaveCommand { get; }

        private async Task SaveAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            ClearStatus();

            if (string.IsNullOrWhiteSpace(UserName))
            {
                SetStatus("Veuillez saisir un nom d'utilisateur.", isError: true);
                return;
            }

            if (!PasswordPolicy.IsValidEmail(Email, out var emailError))
            {
                SetStatus(emailError, isError: true);
                return;
            }

            if (!string.IsNullOrEmpty(NewPassword))
            {
                if (!PasswordPolicy.IsValid(NewPassword, out var passwordError))
                {
                    SetStatus(passwordError, isError: true);
                    return;
                }

                if (NewPassword != ConfirmPassword)
                {
                    SetStatus("La confirmation du nouveau mot de passe ne correspond pas.", isError: true);
                    return;
                }
            }
            else if (!string.IsNullOrEmpty(ConfirmPassword))
            {
                SetStatus("Veuillez saisir un nouveau mot de passe ou vider la confirmation.", isError: true);
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _authService.UpdateProfileAsync(
                    _sessionService.UserId,
                    UserName.Trim(),
                    Email.Trim(),
                    string.IsNullOrEmpty(NewPassword) ? null : NewPassword);

                if (!result.Success)
                {
                    SetStatus(result.Message, isError: true);
                    return;
                }

                _sessionService.OpenSession(result.User);
                UserName = result.User?.UserName ?? UserName.Trim();
                Email = result.User?.Email ?? Email.Trim();
                NewPassword = string.Empty;
                ConfirmPassword = string.Empty;
                SetStatus(result.Message, isError: false);
                ProfileUpdated?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors de la mise à jour du profil : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}