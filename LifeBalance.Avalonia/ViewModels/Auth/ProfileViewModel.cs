using System;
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
            _authService = authService;
            _sessionService = sessionService;

            _userName = _sessionService.CurrentUser?.UserName ?? string.Empty;
            _email = _sessionService.CurrentUser?.Email ?? string.Empty;

            SaveCommand = new AsyncRelayCommand(SaveAsync);
        }

        public string UserName { get => _userName; set => SetProperty(ref _userName, value); }
        public string Email { get => _email; set => SetProperty(ref _email, value); }
        public string NewPassword { get => _newPassword; set => SetProperty(ref _newPassword, value); }
        public string ConfirmPassword { get => _confirmPassword; set => SetProperty(ref _confirmPassword, value); }

        public AsyncRelayCommand SaveCommand { get; }

        private async Task SaveAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            ClearStatus();

            if (!string.IsNullOrEmpty(NewPassword) && NewPassword != ConfirmPassword)
            {
                SetStatus("La confirmation du nouveau mot de passe ne correspond pas.", isError: true);
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _authService.UpdateProfileAsync(
                    _sessionService.UserId,
                    UserName,
                    Email,
                    string.IsNullOrEmpty(NewPassword) ? null : NewPassword);

                if (!result.Success)
                {
                    SetStatus(result.Message, isError: true);
                    return;
                }

                _sessionService.OpenSession(result.User);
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
