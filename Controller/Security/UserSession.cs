using LifeBalance.Models;
using System;

namespace Controller.Security
{
    public static class UserSession
    {
        public static User CurrentUser { get; private set; }
        public static bool IsAuthenticated => CurrentUser != null;

        public static Guid CurrentUserId
        {
            get
            {
                if (CurrentUser == null)
                    throw new UnauthorizedAccessException("Aucun utilisateur connecté.");
                return CurrentUser.Id;
            }
        }

        public static void Start(User user) => CurrentUser = user;
        public static void Clear() => CurrentUser = null;
    }
}