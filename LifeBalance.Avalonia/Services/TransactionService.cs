using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

namespace LifeBalance.Avalonia.Services
{
    public interface ITransactionService
    {
        Task<List<FinancialTransactionModel>> GetTransactionsAsync(
            Guid userId,
            Guid? accountFilter = null,
            Guid? categoryFilter = null,
            int? typeFilter = null,
            DateTime? monthFilter = null,
            CancellationToken ct = default);

        Task<(bool Success, string Message)> AddTransactionAsync(
            Guid userId,
            Guid accountId,
            Guid categoryId,
            int type,
            decimal amount,
            string description,
            DateTime? transactionDate = null,
            CancellationToken ct = default);

        Task UpdateTransactionAsync(Guid userId, Guid transactionId, decimal amount, string description, CancellationToken ct = default);
        Task DeleteTransactionAsync(Guid userId, Guid transactionId, CancellationToken ct = default);
    }

    public sealed class TransactionService : ITransactionService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public TransactionService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<FinancialTransactionModel>> GetTransactionsAsync(
            Guid userId,
            Guid? accountFilter = null,
            Guid? categoryFilter = null,
            int? typeFilter = null,
            DateTime? monthFilter = null,
            CancellationToken ct = default)
        {
            var list = new List<FinancialTransactionModel>();
            DateTime? monthStart = monthFilter.HasValue
                ? new DateTime(monthFilter.Value.Year, monthFilter.Value.Month, 1)
                : null;
            DateTime? monthEnd = monthStart?.AddMonths(1).AddDays(-1);

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                SELECT tr.Id, tr.CompteFinancierId, cf.Nom, tr.CategorieId, cat.Nom,
                       tr.Type, tr.Montant, tr.Description, tr.DateTransaction, tr.DateCreation
                FROM dbo.TransactionsFinancieres tr
                INNER JOIN dbo.ComptesFinanciers cf ON tr.CompteFinancierId = cf.Id
                INNER JOIN dbo.Categories cat ON tr.CategorieId = cat.Id
                WHERE cf.UtilisateurId = @uid
                  AND (@accId IS NULL OR tr.CompteFinancierId = @accId)
                  AND (@catId IS NULL OR tr.CategorieId = @catId)
                  AND (@type IS NULL OR tr.Type = @type)
                  AND (@mStart IS NULL OR (tr.DateTransaction >= @mStart AND tr.DateTransaction <= @mEnd))
                ORDER BY tr.DateTransaction DESC, tr.DateCreation DESC;", conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@accId", (object)accountFilter ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@catId", (object)categoryFilter ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@type", (object)typeFilter ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@mStart", (object)monthStart ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@mEnd", (object)monthEnd ?? DBNull.Value);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new FinancialTransactionModel
                {
                    Id = reader.GetGuid(0),
                    AccountId = reader.GetGuid(1),
                    AccountName = reader.GetString(2),
                    CategoryId = reader.GetGuid(3),
                    CategoryName = reader.GetString(4),
                    TypeValue = reader.GetInt32(5),
                    Amount = reader.GetDecimal(6),
                    Description = reader.GetString(7),
                    TransactionDate = reader.GetDateTime(8),
                    CreatedAt = reader.GetDateTimeOffset(9)
                });
            }

            return list;
        }

        public async Task<(bool Success, string Message)> AddTransactionAsync(
            Guid userId,
            Guid accountId,
            Guid categoryId,
            int type,
            decimal amount,
            string description,
            DateTime? transactionDate = null,
            CancellationToken ct = default)
        {
            if (amount <= 0)
                return (false, "Le montant doit être strictement positif.");

            if (string.IsNullOrWhiteSpace(description))
                return (false, "Veuillez saisir une description.");

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

            // Verify account ownership and non-archived
            await using (var accCmd = new SqlCommand(@"
                SELECT COUNT(1) FROM dbo.ComptesFinanciers
                WHERE Id = @aid AND UtilisateurId = @uid AND EstArchive = 0;", conn))
            {
                accCmd.Parameters.AddWithValue("@aid", accountId);
                accCmd.Parameters.AddWithValue("@uid", userId);
                if (Convert.ToInt32(await accCmd.ExecuteScalarAsync(ct)) == 0)
                    return (false, "Compte financier invalide ou archivé.");
            }

            // Verify category ownership and type match
            await using (var catCmd = new SqlCommand(@"
                SELECT TypeCategorie FROM dbo.Categories
                WHERE Id = @cid AND UtilisateurId = @uid;", conn))
            {
                catCmd.Parameters.AddWithValue("@cid", categoryId);
                catCmd.Parameters.AddWithValue("@uid", userId);
                object result = await catCmd.ExecuteScalarAsync(ct);
                if (result == null)
                    return (false, "Catégorie introuvable.");
                if (Convert.ToInt32(result) != type)
                    return (false, "Le type de la transaction ne correspond pas au type de la catégorie.");
            }

            await using (var insertCmd = new SqlCommand(@"
                INSERT INTO dbo.TransactionsFinancieres
                (Id, CompteFinancierId, CategorieId, Type, Montant, Description, DateTransaction, DateCreation)
                VALUES (@id, @aid, @cid, @type, @montant, @desc, @date, @created);", conn))
            {
                insertCmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                insertCmd.Parameters.AddWithValue("@aid", accountId);
                insertCmd.Parameters.AddWithValue("@cid", categoryId);
                insertCmd.Parameters.AddWithValue("@type", type);
                insertCmd.Parameters.AddWithValue("@montant", amount);
                insertCmd.Parameters.AddWithValue("@desc", description.Trim());
                insertCmd.Parameters.AddWithValue("@date", (transactionDate ?? DateTime.Today).Date);
                insertCmd.Parameters.AddWithValue("@created", DateTimeOffset.Now);
                await insertCmd.ExecuteNonQueryAsync(ct);
            }

            return (true, "Transaction enregistrée.");
        }

        public async Task UpdateTransactionAsync(Guid userId, Guid transactionId, decimal amount, string description, CancellationToken ct = default)
        {
            if (amount <= 0 || string.IsNullOrWhiteSpace(description))
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                UPDATE tr
                SET tr.Montant = @montant,
                    tr.Description = @desc
                FROM dbo.TransactionsFinancieres tr
                INNER JOIN dbo.ComptesFinanciers cf ON tr.CompteFinancierId = cf.Id
                WHERE tr.Id = @id AND cf.UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@id", transactionId);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@montant", amount);
            cmd.Parameters.AddWithValue("@desc", description.Trim());
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task DeleteTransactionAsync(Guid userId, Guid transactionId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                DELETE tr
                FROM dbo.TransactionsFinancieres tr
                INNER JOIN dbo.ComptesFinanciers cf ON tr.CompteFinancierId = cf.Id
                WHERE tr.Id = @id AND cf.UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@id", transactionId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }
}
