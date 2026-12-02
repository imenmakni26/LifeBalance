using System;
using LifeBalance.Avalonia.Models;

namespace LifeBalance.Avalonia.Services
{
    public interface IUserSessionService
    {
        UserAccount CurrentUser { get; }
        Guid UserId { get; }
        string DisplayName { get; }
        string Email { get; }
        bool IsAuthenticated { get; }
        void OpenSession(UserAccount user);
        void CloseSession();
    }

    public sealed class UserSessionService : IUserSessionService
    {
        public UserAccount CurrentUser { get; private set; }

        public Guid UserId =>
            CurrentUser?.Id ?? throw new InvalidOperationException("Aucun utilisateur connecté.");

        public string DisplayName =>
            !string.IsNullOrWhiteSpace(CurrentUser?.UserName)
                ? CurrentUser.UserName
                : CurrentUser?.Email ?? "Utilisateur";

        public string Email => CurrentUser?.Email ?? string.Empty;

        public bool IsAuthenticated => CurrentUser != null;

        public void OpenSession(UserAccount user)
        {
            CurrentUser = user ?? throw new ArgumentNullException(nameof(user));
        }

        public void CloseSession()
        {
            CurrentUser = null;
        }
    }
}
