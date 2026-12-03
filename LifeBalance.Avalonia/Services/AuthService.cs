using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LifeBalance.Avalonia.Services
{
    public sealed class AuthResult
    {
        public bool Success { get; init; }
        public string Message { get; init; }
        public UserAccount User { get; init; }

        public static AuthResult Ok(UserAccount user, string message = null) =>
            new AuthResult { Success = true, User = user, Message = message };

        public static AuthResult Fail(string message) =>
            new AuthResult { Success = false, Message = message };
    }

    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(string identifier, string password, CancellationToken ct = default);
        Task<AuthResult> RegisterAsync(string userName, string email, string password, string confirmPassword, CancellationToken ct = default);
        Task<AuthResult> UpdateProfileAsync(Guid userId, string userName, string email, string newPassword = null, CancellationToken ct = default);
    }

    /// <summary>
    /// Handles authentication via Entity Framework Core, preserving SHA-256 salted hashing and 5-attempt lockout.
    /// </summary>
    public sealed class AuthService : IAuthService
    {
        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public AuthService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<AuthResult> LoginAsync(string identifier, string password, CancellationToken ct = default)
        {
            string trimmed = identifier?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed) || string.IsNullOrEmpty(password))
                return AuthResult.Fail("Veuillez saisir votre identifiant et votre mot de passe.");

            string normalized = trimmed.ToUpperInvariant();

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var user = await db.Utilisateurs.FirstOrDefaultAsync(
                u => u.NomUtilisateurNormalise == normalized || u.EmailNormalise == normalized, ct);

            if (user == null)
                return AuthResult.Fail("Identifiant ou mot de passe incorrect.");

            if (user.VerrouillageActif && (!user.FinVerrouillage.HasValue || user.FinVerrouillage.Value > DateTimeOffset.Now))
                return AuthResult.Fail("Ce compte est temporairement verrouillé.");

            if (!VerifyPassword(password, user.HashMotDePasse, user.JetonsSecurite))
            {
                user.NombreEchecsAcces += 1;
                if (user.NombreEchecsAcces >= MaxFailedAttempts)
                {
                    user.VerrouillageActif = true;
                    user.FinVerrouillage = DateTimeOffset.Now.Add(LockoutDuration);
                }
                await db.SaveChangesAsync(ct);
                return AuthResult.Fail("Identifiant ou mot de passe incorrect.");
            }

            user.NombreEchecsAcces = 0;
            user.VerrouillageActif = false;
            user.FinVerrouillage = null;
            await db.SaveChangesAsync(ct);

            return AuthResult.Ok(new UserAccount
            {
                Id = user.Id,
                UserName = user.NomUtilisateur,
                Email = user.Email
            });
        }

        public async Task<AuthResult> RegisterAsync(
            string userName,
            string email,
            string password,
            string confirmPassword,
            CancellationToken ct = default)
        {
            string trimmedName = userName?.Trim() ?? string.Empty;
            string trimmedEmail = email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(trimmedName) ||
                string.IsNullOrWhiteSpace(trimmedEmail) ||
                string.IsNullOrEmpty(password))
            {
                return AuthResult.Fail("Veuillez remplir tous les champs obligatoires.");
            }

            if (password.Length < 6)
                return AuthResult.Fail("Le mot de passe doit contenir au moins 6 caractères.");

            if (password != confirmPassword)
                return AuthResult.Fail("La confirmation du mot de passe ne correspond pas.");

            string normalizedName = trimmedName.ToUpperInvariant();
            string normalizedEmail = trimmedEmail.ToUpperInvariant();

            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            bool exists = await db.Utilisateurs.AnyAsync(
                u => u.NomUtilisateurNormalise == normalizedName || u.EmailNormalise == normalizedEmail, ct);
            if (exists)
                return AuthResult.Fail("Ce nom d'utilisateur ou cette adresse e-mail est déjà utilisé.");

            string salt = Guid.NewGuid().ToString("N");
            var entity = new UtilisateurEntity
            {
                Id = Guid.NewGuid(),
                NomUtilisateur = trimmedName,
                NomUtilisateurNormalise = normalizedName,
                Email = trimmedEmail,
                EmailNormalise = normalizedEmail,
                EmailConfirme = false,
                JetonsSecurite = salt,
                JetonsConcurrence = Guid.NewGuid().ToString(),
                HashMotDePasse = HashPassword(password, salt),
                TelephoneConfirme = false,
                AuthentificationDeuxFacteurs = false,
                VerrouillageActif = false,
                NombreEchecsAcces = 0
            };

            db.Utilisateurs.Add(entity);
            await db.SaveChangesAsync(ct);

            return AuthResult.Ok(new UserAccount
            {
                Id = entity.Id,
                UserName = entity.NomUtilisateur,
                Email = entity.Email
            }, "Compte créé avec succès. Vous pouvez maintenant vous connecter.");
        }

        public async Task<AuthResult> UpdateProfileAsync(
            Guid userId,
            string userName,
            string email,
            string newPassword = null,
            CancellationToken ct = default)
        {
            string trimmedName = userName?.Trim() ?? string.Empty;
            string trimmedEmail = email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(trimmedName) || string.IsNullOrWhiteSpace(trimmedEmail))
                return AuthResult.Fail("Le nom d'utilisateur et l'e-mail sont obligatoires.");

            if (!string.IsNullOrEmpty(newPassword) && newPassword.Length < 6)
                return AuthResult.Fail("Le nouveau mot de passe doit contenir au moins 6 caractères.");

            string normalizedName = trimmedName.ToUpperInvariant();
            string normalizedEmail = trimmedEmail.ToUpperInvariant();

            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var user = await db.Utilisateurs.FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user == null)
                return AuthResult.Fail("Utilisateur introuvable.");

            bool conflict = await db.Utilisateurs.AnyAsync(
                u => u.Id != userId && (u.NomUtilisateurNormalise == normalizedName || u.EmailNormalise == normalizedEmail), ct);
            if (conflict)
                return AuthResult.Fail("Ce nom d'utilisateur ou cette adresse e-mail est déjà utilisé.");

            user.NomUtilisateur = trimmedName;
            user.NomUtilisateurNormalise = normalizedName;
            user.Email = trimmedEmail;
            user.EmailNormalise = normalizedEmail;

            if (!string.IsNullOrEmpty(newPassword))
            {
                string salt = Guid.NewGuid().ToString("N");
                user.JetonsSecurite = salt;
                user.HashMotDePasse = HashPassword(newPassword, salt);
            }

            await db.SaveChangesAsync(ct);

            return AuthResult.Ok(new UserAccount
            {
                Id = user.Id,
                UserName = user.NomUtilisateur,
                Email = user.Email
            }, "Profil mis à jour avec succès.");
        }

        public static string HashPassword(string password, string salt)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes($"{salt}:{password}"));
            return Convert.ToBase64String(bytes);
        }

        public static bool VerifyPassword(string password, string storedHash, string salt)
        {
            if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(salt))
                return false;

            string computed = HashPassword(password, salt);
            return string.Equals(computed, storedHash, StringComparison.Ordinal);
        }
    }
}
