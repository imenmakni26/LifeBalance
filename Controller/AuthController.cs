using Controller.Data;
using Controller.Security;
using LifeBalance.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Controller.Services
{
    public class AuthController
    {
        public async Task<(bool Success, string Message)> RegisterAsync(string userName, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password) || password.Length < 8)
                return (false, "Veuillez remplir tous les champs (mot de passe : 8 caractères minimum).");

            email = email.Trim().ToLowerInvariant();
            userName = userName.Trim();

            using (var db = DbConnectionFactory.CreateContext())
            {
                bool exists = await db.Users.AnyAsync(u => u.Email == email || u.UserName == userName);
                if (exists)
                    return (false, "Cet email ou ce nom d'utilisateur est déjà utilisé.");

                var user = new User
                {
                    UserName = userName,
                    Email = email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
                };

                db.Users.Add(user);
                await db.SaveChangesAsync();
                return (true, "Compte créé avec succès.");
            }
        }

        public async Task<(bool Success, string Message)> LoginAsync(string email, string password)
        {
            email = email.Trim().ToLowerInvariant();

            using (var db = DbConnectionFactory.CreateContext())
            {
                var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);
                if (user == null)
                    return (false, "Email ou mot de passe incorrect.");

                if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
                    return (false, $"Compte verrouillé jusqu'à {user.LockoutEnd.Value.ToLocalTime():HH:mm}.");

                if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    user.AccessFailedCount++;
                    if (user.AccessFailedCount >= 5)
                    {
                        user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                        user.AccessFailedCount = 0;
                    }
                    await db.SaveChangesAsync();
                    return (false, "Email ou mot de passe incorrect.");
                }

                user.AccessFailedCount = 0;
                user.LockoutEnd = null;
                await db.SaveChangesAsync();

                UserSession.Start(user);
                return (true, $"Bienvenue {user.UserName} !");
            }
        }

        public void Logout() => UserSession.Clear();
    }
}