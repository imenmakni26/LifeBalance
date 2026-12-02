using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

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
    }

    /// <summary>
    /// Preserves the WinForms authentication rules: SHA-256 salted hashing and 5-attempt 15-minute lockout.
    /// </summary>
    public sealed class AuthService : IAuthService
    {
        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        private readonly ISqlConnectionFactory _connectionFactory;

        public AuthService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<AuthResult> LoginAsync(string identifier, string password, CancellationToken ct = default)
        {
            string trimmed = identifier?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed) || string.IsNullOrEmpty(password))
                return AuthResult.Fail("Veuillez saisir votre identifiant et votre mot de passe.");

            string normalized = trimmed.ToUpperInvariant();

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                SELECT Id, NomUtilisateur, Email, HashMotDePasse, JetonsSecurite,
                       VerrouillageActif, FinVerrouillage, NombreEchecsAcces
                FROM dbo.Utilisateurs
                WHERE NomUtilisateurNormalise = @norm OR EmailNormalise = @norm;", conn);
            cmd.Parameters.AddWithValue("@norm", normalized);

            Guid userId = Guid.Empty;
            string userName = null;
            string email = null;
            string storedHash = null;
            string salt = null;
            bool isLocked = false;
            DateTimeOffset? lockoutEnd = null;
            int failedCount = 0;

            await using (var reader = await cmd.ExecuteReaderAsync(ct))
            {
                if (!await reader.ReadAsync(ct))
                    return AuthResult.Fail("Identifiant ou mot de passe incorrect.");

                userId = reader.GetGuid(0);
                userName = reader.IsDBNull(1) ? null : reader.GetString(1);
                email = reader.IsDBNull(2) ? null : reader.GetString(2);
                storedHash = reader.IsDBNull(3) ? null : reader.GetString(3);
                salt = reader.IsDBNull(4) ? null : reader.GetString(4);
                isLocked = reader.GetBoolean(5);
                lockoutEnd = reader.IsDBNull(6) ? null : reader.GetDateTimeOffset(6);
                failedCount = reader.GetInt32(7);
            }

            if (isLocked && (!lockoutEnd.HasValue || lockoutEnd.Value > DateTimeOffset.Now))
                return AuthResult.Fail("Ce compte est temporairement verrouillé.");

            if (!VerifyPassword(password, storedHash, salt))
            {
                int nextFailedCount = failedCount + 1;
                bool lockNow = nextFailedCount >= MaxFailedAttempts;
                DateTimeOffset? nextLockoutEnd = lockNow ? DateTimeOffset.Now.Add(LockoutDuration) : null;

                await using var failCmd = new SqlCommand(@"
                    UPDATE dbo.Utilisateurs
                    SET NombreEchecsAcces = @count,
                        VerrouillageActif = @locked,
                        FinVerrouillage = @lockoutEnd
                    WHERE Id = @id;", conn);
                failCmd.Parameters.AddWithValue("@count", nextFailedCount);
                failCmd.Parameters.AddWithValue("@locked", lockNow);
                failCmd.Parameters.AddWithValue("@lockoutEnd", (object)nextLockoutEnd ?? DBNull.Value);
                failCmd.Parameters.AddWithValue("@id", userId);
                await failCmd.ExecuteNonQueryAsync(ct);

                return AuthResult.Fail("Identifiant ou mot de passe incorrect.");
            }

            await using (var resetCmd = new SqlCommand(@"
                UPDATE dbo.Utilisateurs
                SET NombreEchecsAcces = 0,
                    VerrouillageActif = 0,
                    FinVerrouillage = NULL
                WHERE Id = @id;", conn))
            {
                resetCmd.Parameters.AddWithValue("@id", userId);
                await resetCmd.ExecuteNonQueryAsync(ct);
            }

            return AuthResult.Ok(new UserAccount
            {
                Id = userId,
                UserName = userName,
                Email = email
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

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

            await using (var existsCmd = new SqlCommand(@"
                SELECT COUNT(1)
                FROM dbo.Utilisateurs
                WHERE NomUtilisateurNormalise = @name OR EmailNormalise = @email;", conn))
            {
                existsCmd.Parameters.AddWithValue("@name", normalizedName);
                existsCmd.Parameters.AddWithValue("@email", normalizedEmail);
                int count = Convert.ToInt32(await existsCmd.ExecuteScalarAsync(ct));
                if (count > 0)
                    return AuthResult.Fail("Ce nom d'utilisateur ou cette adresse e-mail est déjà utilisé.");
            }

            Guid newId = Guid.NewGuid();
            string salt = Guid.NewGuid().ToString("N");
            string hash = HashPassword(password, salt);

            await using (var insertCmd = new SqlCommand(@"
                INSERT INTO dbo.Utilisateurs
                (Id, NomUtilisateur, NomUtilisateurNormalise, Email, EmailNormalise, EmailConfirme,
                 HashMotDePasse, JetonsSecurite, JetonsConcurrence, TelephoneConfirme,
                 AuthentificationDeuxFacteurs, VerrouillageActif, NombreEchecsAcces)
                VALUES
                (@id, @name, @normName, @email, @normEmail, 0,
                 @hash, @salt, @concurrency, 0,
                 0, 0, 0);", conn))
            {
                insertCmd.Parameters.AddWithValue("@id", newId);
                insertCmd.Parameters.AddWithValue("@name", trimmedName);
                insertCmd.Parameters.AddWithValue("@normName", normalizedName);
                insertCmd.Parameters.AddWithValue("@email", trimmedEmail);
                insertCmd.Parameters.AddWithValue("@normEmail", normalizedEmail);
                insertCmd.Parameters.AddWithValue("@hash", hash);
                insertCmd.Parameters.AddWithValue("@salt", salt);
                insertCmd.Parameters.AddWithValue("@concurrency", Guid.NewGuid().ToString());
                await insertCmd.ExecuteNonQueryAsync(ct);
            }

            return AuthResult.Ok(new UserAccount
            {
                Id = newId,
                UserName = trimmedName,
                Email = trimmedEmail
            }, "Compte créé avec succès. Vous pouvez maintenant vous connecter.");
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
