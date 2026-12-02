using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

namespace LifeBalance.Avalonia.Services
{
    public interface IFinanceAccountService
    {
        Task<List<FinancialAccountModel>> GetAccountsAsync(Guid userId, bool activeOnly = false, CancellationToken ct = default);
        Task AddAccountAsync(Guid userId, string name, int type, decimal initialBalance, string currency = "TND", CancellationToken ct = default);
        Task ToggleArchiveAsync(Guid userId, Guid accountId, CancellationToken ct = default);
        Task DeleteAccountAsync(Guid userId, Guid accountId, CancellationToken ct = default);
    }

    public sealed class FinanceAccountService : IFinanceAccountService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public FinanceAccountService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<FinancialAccountModel>> GetAccountsAsync(Guid userId, bool activeOnly = false, CancellationToken ct = default)
        {
            var list = new List<FinancialAccountModel>();
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                SELECT cf.Id, cf.UtilisateurId, cf.Nom, cf.TypeCompte, cf.SoldeInitial, cf.Devise, cf.EstArchive,
                       cf.SoldeInitial + COALESCE(SUM(CASE WHEN tr.Type = 0 THEN tr.Montant WHEN tr.Type = 1 THEN -tr.Montant ELSE 0 END), 0) AS SoldeActuel
                FROM dbo.ComptesFinanciers cf
                LEFT JOIN dbo.TransactionsFinancieres tr ON tr.CompteFinancierId = cf.Id
                WHERE cf.UtilisateurId = @uid AND (@activeOnly = 0 OR cf.EstArchive = 0)
                GROUP BY cf.Id, cf.UtilisateurId, cf.Nom, cf.TypeCompte, cf.SoldeInitial, cf.Devise, cf.EstArchive
                ORDER BY cf.EstArchive, cf.Nom;", conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@activeOnly", activeOnly ? 1 : 0);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new FinancialAccountModel
                {
                    Id = reader.GetGuid(0),
                    UserId = reader.GetGuid(1),
                    Name = reader.GetString(2),
                    TypeValue = reader.GetInt32(3),
                    InitialBalance = reader.GetDecimal(4),
                    Currency = reader.GetString(5),
                    IsArchived = reader.GetBoolean(6),
                    CurrentBalance = reader.GetDecimal(7)
                });
            }

            return list;
        }

        public async Task AddAccountAsync(Guid userId, string name, int type, decimal initialBalance, string currency = "TND", CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            string normCurrency = string.IsNullOrWhiteSpace(currency) ? "TND" : currency.Trim().ToUpperInvariant();
            if (normCurrency.Length > 3)
                normCurrency = normCurrency.Substring(0, 3);

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                INSERT INTO dbo.ComptesFinanciers (Id, UtilisateurId, Nom, TypeCompte, SoldeInitial, Devise, EstArchive)
                VALUES (@id, @uid, @nom, @type, @solde, @devise, 0);", conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@nom", name.Trim());
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@solde", initialBalance);
            cmd.Parameters.AddWithValue("@devise", normCurrency);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task ToggleArchiveAsync(Guid userId, Guid accountId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                UPDATE dbo.ComptesFinanciers
                SET EstArchive = CASE WHEN EstArchive = 1 THEN 0 ELSE 1 END
                WHERE Id = @id AND UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@id", accountId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task DeleteAccountAsync(Guid userId, Guid accountId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                DELETE FROM dbo.ComptesFinanciers
                WHERE Id = @id AND UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@id", accountId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }
}
