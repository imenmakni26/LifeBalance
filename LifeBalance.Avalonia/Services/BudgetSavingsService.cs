using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

namespace LifeBalance.Avalonia.Services
{
    public interface IBudgetSavingsService
    {
        Task<List<BudgetModel>> GetBudgetsAsync(Guid userId, CancellationToken ct = default);
        Task AddBudgetAsync(Guid userId, Guid? categoryId, decimal amountLimit, DateTime startDate, DateTime endDate, CancellationToken ct = default);
        Task DeleteBudgetAsync(Guid userId, Guid budgetId, CancellationToken ct = default);

        Task<List<SavingsGoalModel>> GetSavingsGoalsAsync(Guid userId, CancellationToken ct = default);
        Task AddSavingsGoalAsync(Guid userId, string name, decimal targetAmount, DateTime? deadline = null, CancellationToken ct = default);
        Task AddContributionAsync(Guid userId, Guid goalId, decimal amount, string note = null, CancellationToken ct = default);
        Task DeleteSavingsGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default);

        Task<List<PlannedPaymentModel>> GetPlannedPaymentsAsync(Guid userId, CancellationToken ct = default);
        Task AddPlannedPaymentAsync(Guid userId, Guid categoryId, string name, decimal amount, DateTime dueDate, CancellationToken ct = default);
        Task<(bool Success, string Message)> ConfirmPlannedPaymentAsync(Guid userId, Guid paymentId, Guid accountId, string idempotencyKey, CancellationToken ct = default);
        Task CancelPlannedPaymentAsync(Guid userId, Guid paymentId, CancellationToken ct = default);
    }

    public sealed class BudgetSavingsService : IBudgetSavingsService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public BudgetSavingsService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<BudgetModel>> GetBudgetsAsync(Guid userId, CancellationToken ct = default)
        {
            var list = new List<BudgetModel>();
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                SELECT b.Id, b.CategorieId, COALESCE(cat.Nom, 'Global'), b.MontantLimite, b.DateDebut, b.DateFin,
                       COALESCE((
                           SELECT SUM(tr.Montant)
                           FROM dbo.TransactionsFinancieres tr
                           INNER JOIN dbo.ComptesFinanciers cf ON tr.CompteFinancierId = cf.Id
                           WHERE cf.UtilisateurId = @uid
                             AND tr.Type = 1
                             AND tr.DateTransaction >= b.DateDebut
                             AND tr.DateTransaction <= b.DateFin
                             AND (b.CategorieId IS NULL OR tr.CategorieId = b.CategorieId)
                       ), 0) AS Consomme
                FROM dbo.Budgets b
                LEFT JOIN dbo.Categories cat ON b.CategorieId = cat.Id
                WHERE b.UtilisateurId = @uid
                ORDER BY b.DateDebut DESC;", conn);
            cmd.Parameters.AddWithValue("@uid", userId);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new BudgetModel
                {
                    Id = reader.GetGuid(0),
                    CategoryId = reader.IsDBNull(1) ? null : reader.GetGuid(1),
                    CategoryName = reader.GetString(2),
                    AmountLimit = reader.GetDecimal(3),
                    StartDate = reader.GetDateTime(4),
                    EndDate = reader.GetDateTime(5),
                    Consumed = reader.GetDecimal(6)
                });
            }

            return list;
        }

        public async Task AddBudgetAsync(Guid userId, Guid? categoryId, decimal amountLimit, DateTime startDate, DateTime endDate, CancellationToken ct = default)
        {
            if (amountLimit <= 0)
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Budgets (Id, UtilisateurId, CategorieId, MontantLimite, DateDebut, DateFin)
                VALUES (@id, @uid, @cid, @limit, @start, @end);", conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@cid", (object)categoryId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@limit", amountLimit);
            cmd.Parameters.AddWithValue("@start", startDate.Date);
            cmd.Parameters.AddWithValue("@end", endDate.Date);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task DeleteBudgetAsync(Guid userId, Guid budgetId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand("DELETE FROM dbo.Budgets WHERE Id = @id AND UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@id", budgetId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task<List<SavingsGoalModel>> GetSavingsGoalsAsync(Guid userId, CancellationToken ct = default)
        {
            var list = new List<SavingsGoalModel>();
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                SELECT oe.Id, oe.Nom, oe.Description, oe.MontantCible, oe.DateLimite, oe.DateCreation, oe.Statut,
                       COALESCE(SUM(ce.Montant), 0) AS Cumul
                FROM dbo.ObjectifsEpargne oe
                LEFT JOIN dbo.ContributionsEpargne ce ON ce.ObjectifEpargneId = oe.Id
                WHERE oe.UtilisateurId = @uid
                GROUP BY oe.Id, oe.Nom, oe.Description, oe.MontantCible, oe.DateLimite, oe.DateCreation, oe.Statut
                ORDER BY oe.DateCreation DESC;", conn);
            cmd.Parameters.AddWithValue("@uid", userId);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new SavingsGoalModel
                {
                    Id = reader.GetGuid(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                    TargetAmount = reader.GetDecimal(3),
                    Deadline = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                    CreatedAt = reader.GetDateTimeOffset(5),
                    Status = reader.GetInt32(6),
                    AccumulatedAmount = reader.GetDecimal(7)
                });
            }

            return list;
        }

        public async Task AddSavingsGoalAsync(Guid userId, string name, decimal targetAmount, DateTime? deadline = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name) || targetAmount <= 0)
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                INSERT INTO dbo.ObjectifsEpargne (Id, UtilisateurId, Nom, MontantCible, DateLimite, DateCreation, Statut)
                VALUES (@id, @uid, @nom, @target, @deadline, @created, 0);", conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@nom", name.Trim());
            cmd.Parameters.AddWithValue("@target", targetAmount);
            cmd.Parameters.AddWithValue("@deadline", (object)deadline ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@created", DateTimeOffset.Now);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task AddContributionAsync(Guid userId, Guid goalId, decimal amount, string note = null, CancellationToken ct = default)
        {
            if (amount <= 0)
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                IF EXISTS (SELECT 1 FROM dbo.ObjectifsEpargne WHERE Id = @gid AND UtilisateurId = @uid)
                BEGIN
                    INSERT INTO dbo.ContributionsEpargne (Id, ObjectifEpargneId, Montant, DateContribution, Note)
                    VALUES (@id, @gid, @montant, @date, @note);
                END", conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@gid", goalId);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@montant", amount);
            cmd.Parameters.AddWithValue("@date", DateTime.Today);
            cmd.Parameters.AddWithValue("@note", string.IsNullOrWhiteSpace(note) ? DBNull.Value : note.Trim());
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task DeleteSavingsGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand("DELETE FROM dbo.ObjectifsEpargne WHERE Id = @id AND UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@id", goalId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task<List<PlannedPaymentModel>> GetPlannedPaymentsAsync(Guid userId, CancellationToken ct = default)
        {
            var list = new List<PlannedPaymentModel>();
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                SELECT pp.Id, pp.CategorieId, cat.Nom, pp.Nom, pp.Montant, pp.DateEcheance, pp.Statut, pp.TransactionId
                FROM dbo.PaiementsPlanifies pp
                INNER JOIN dbo.Categories cat ON pp.CategorieId = cat.Id
                WHERE pp.UtilisateurId = @uid
                ORDER BY pp.DateEcheance ASC;", conn);
            cmd.Parameters.AddWithValue("@uid", userId);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new PlannedPaymentModel
                {
                    Id = reader.GetGuid(0),
                    CategoryId = reader.GetGuid(1),
                    CategoryName = reader.GetString(2),
                    Name = reader.GetString(3),
                    Amount = reader.GetDecimal(4),
                    DueDate = reader.GetDateTime(5),
                    Status = reader.GetInt32(6),
                    TransactionId = reader.IsDBNull(7) ? null : reader.GetGuid(7)
                });
            }

            return list;
        }

        public async Task AddPlannedPaymentAsync(Guid userId, Guid categoryId, string name, decimal amount, DateTime dueDate, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name) || amount <= 0)
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                INSERT INTO dbo.PaiementsPlanifies (Id, UtilisateurId, CategorieId, Nom, Montant, DateEcheance, Statut)
                VALUES (@id, @uid, @cid, @nom, @montant, @due, 0);", conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@cid", categoryId);
            cmd.Parameters.AddWithValue("@nom", name.Trim());
            cmd.Parameters.AddWithValue("@montant", amount);
            cmd.Parameters.AddWithValue("@due", dueDate.Date);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        /// <summary>
        /// Atomically confirms a planned payment inside a SQL transaction:
        /// checks idempotency key, verifies ownership and Planned status, creates the Expense transaction,
        /// links TransactionId, sets status to Paid, and records the idempotency key.
        /// </summary>
        public async Task<(bool Success, string Message)> ConfirmPlannedPaymentAsync(
            Guid userId,
            Guid paymentId,
            Guid accountId,
            string idempotencyKey,
            CancellationToken ct = default)
        {
            const string operation = "ConfirmPlannedPayment";
            string requestHash = ComputeSha256($"{paymentId}:{accountId}");

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(ct);

            try
            {
                // 1. Check idempotency key
                await using (var idemCmd = new SqlCommand(@"
                    SELECT EmpreinteRequete, CodeStatutReponse
                    FROM dbo.EnregistrementsIdempotence
                    WHERE UtilisateurId = @uid AND Operation = @op AND Cle = @key;", conn, tx))
                {
                    idemCmd.Parameters.AddWithValue("@uid", userId);
                    idemCmd.Parameters.AddWithValue("@op", operation);
                    idemCmd.Parameters.AddWithValue("@key", idempotencyKey);
                    await using var reader = await idemCmd.ExecuteReaderAsync(ct);
                    if (await reader.ReadAsync(ct))
                    {
                        string existingHash = reader.GetString(0);
                        await tx.RollbackAsync(ct);
                        return existingHash == requestHash
                            ? (true, "Paiement déjà confirmé (idempotent).")
                            : (false, "Conflit de clé d'idempotence.");
                    }
                }

                // 2. Load planned payment & verify ownership + status
                Guid categoryId;
                string paymentName;
                decimal amount;
                int status;
                byte[] rowVersion;

                await using (var payCmd = new SqlCommand(@"
                    SELECT CategorieId, Nom, Montant, Statut, VersionLigne
                    FROM dbo.PaiementsPlanifies
                    WHERE Id = @pid AND UtilisateurId = @uid;", conn, tx))
                {
                    payCmd.Parameters.AddWithValue("@pid", paymentId);
                    payCmd.Parameters.AddWithValue("@uid", userId);
                    await using var reader = await payCmd.ExecuteReaderAsync(ct);
                    if (!await reader.ReadAsync(ct))
                    {
                        await tx.RollbackAsync(ct);
                        return (false, "Paiement planifié introuvable.");
                    }
                    categoryId = reader.GetGuid(0);
                    paymentName = reader.GetString(1);
                    amount = reader.GetDecimal(2);
                    status = reader.GetInt32(3);
                    rowVersion = (byte[])reader["VersionLigne"];
                }

                if (status != 0)
                {
                    await tx.RollbackAsync(ct);
                    return (false, "Ce paiement a déjà été traité ou annulé.");
                }

                // 3. Verify account ownership and active status
                await using (var accCmd = new SqlCommand(@"
                    SELECT COUNT(1) FROM dbo.ComptesFinanciers
                    WHERE Id = @aid AND UtilisateurId = @uid AND EstArchive = 0;", conn, tx))
                {
                    accCmd.Parameters.AddWithValue("@aid", accountId);
                    accCmd.Parameters.AddWithValue("@uid", userId);
                    if (Convert.ToInt32(await accCmd.ExecuteScalarAsync(ct)) == 0)
                    {
                        await tx.RollbackAsync(ct);
                        return (false, "Compte financier invalide ou archivé.");
                    }
                }

                // 4. Create the real Expense FinancialTransaction
                Guid trxId = Guid.NewGuid();
                await using (var trxCmd = new SqlCommand(@"
                    INSERT INTO dbo.TransactionsFinancieres
                    (Id, CompteFinancierId, CategorieId, Type, Montant, Description, DateTransaction, DateCreation)
                    VALUES (@tid, @aid, @cid, 1, @montant, @desc, @date, @now);", conn, tx))
                {
                    trxCmd.Parameters.AddWithValue("@tid", trxId);
                    trxCmd.Parameters.AddWithValue("@aid", accountId);
                    trxCmd.Parameters.AddWithValue("@cid", categoryId);
                    trxCmd.Parameters.AddWithValue("@montant", amount);
                    trxCmd.Parameters.AddWithValue("@desc", paymentName);
                    trxCmd.Parameters.AddWithValue("@date", DateTime.Today);
                    trxCmd.Parameters.AddWithValue("@now", DateTimeOffset.Now);
                    await trxCmd.ExecuteNonQueryAsync(ct);
                }

                // 5. Update PlannedPayment with optimistic concurrency (VersionLigne)
                await using (var updCmd = new SqlCommand(@"
                    UPDATE dbo.PaiementsPlanifies
                    SET Statut = 1, TransactionId = @tid
                    WHERE Id = @pid AND UtilisateurId = @uid AND Statut = 0 AND VersionLigne = @rv;", conn, tx))
                {
                    updCmd.Parameters.AddWithValue("@tid", trxId);
                    updCmd.Parameters.AddWithValue("@pid", paymentId);
                    updCmd.Parameters.AddWithValue("@uid", userId);
                    updCmd.Parameters.AddWithValue("@rv", rowVersion);
                    int updated = await updCmd.ExecuteNonQueryAsync(ct);
                    if (updated == 0)
                    {
                        await tx.RollbackAsync(ct);
                        return (false, "Conflit de concurrence : le paiement a été modifié entre-temps.");
                    }
                }

                // 6. Save idempotency record
                await using (var saveIdemCmd = new SqlCommand(@"
                    INSERT INTO dbo.EnregistrementsIdempotence
                    (Id, UtilisateurId, Operation, Cle, EmpreinteRequete, CodeStatutReponse, CorpsReponse, DateCreation, DateExpiration)
                    VALUES (@id, @uid, @op, @key, @hash, 201, @body, @now, @exp);", conn, tx))
                {
                    saveIdemCmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                    saveIdemCmd.Parameters.AddWithValue("@uid", userId);
                    saveIdemCmd.Parameters.AddWithValue("@op", operation);
                    saveIdemCmd.Parameters.AddWithValue("@key", idempotencyKey);
                    saveIdemCmd.Parameters.AddWithValue("@hash", requestHash);
                    saveIdemCmd.Parameters.AddWithValue("@body", $"{{\"transactionId\":\"{trxId}\"}}");
                    saveIdemCmd.Parameters.AddWithValue("@now", DateTimeOffset.Now);
                    saveIdemCmd.Parameters.AddWithValue("@exp", DateTimeOffset.Now.AddHours(24));
                    await saveIdemCmd.ExecuteNonQueryAsync(ct);
                }

                await tx.CommitAsync(ct);
                return (true, "Paiement confirmé et dépense enregistrée.");
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task CancelPlannedPaymentAsync(Guid userId, Guid paymentId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                UPDATE dbo.PaiementsPlanifies
                SET Statut = 2
                WHERE Id = @pid AND UtilisateurId = @uid AND Statut = 0;", conn);
            cmd.Parameters.AddWithValue("@pid", paymentId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        private static string ComputeSha256(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
