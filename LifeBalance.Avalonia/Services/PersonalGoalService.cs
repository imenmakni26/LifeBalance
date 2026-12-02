using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

namespace LifeBalance.Avalonia.Services
{
    public interface IPersonalGoalService
    {
        Task<List<PersonalGoalModel>> GetGoalsAsync(Guid userId, CancellationToken ct = default);
        Task AddGoalAsync(Guid userId, string name, string description, DateTime? targetDate, CancellationToken ct = default);
        Task UpdateStatusAsync(Guid userId, Guid goalId, int status, CancellationToken ct = default);
        Task DeleteGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default);
    }

    public sealed class PersonalGoalService : IPersonalGoalService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public PersonalGoalService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<PersonalGoalModel>> GetGoalsAsync(Guid userId, CancellationToken ct = default)
        {
            var goals = new List<PersonalGoalModel>();
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                SELECT op.Id, op.Nom, op.Description, op.DateCible, op.Statut,
                       (SELECT COUNT(1) FROM dbo.TachesObjectifs to2 WHERE to2.ObjectifId = op.Id)
                FROM dbo.ObjectifsPersonnels op
                WHERE op.UtilisateurId = @uid
                ORDER BY op.Statut, op.DateCible, op.Nom;", conn);
            cmd.Parameters.AddWithValue("@uid", userId);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                goals.Add(new PersonalGoalModel
                {
                    Id = reader.GetGuid(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                    TargetDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                    Status = reader.GetInt32(4),
                    LinkedTasksCount = reader.GetInt32(5)
                });
            }

            return goals;
        }

        public async Task AddGoalAsync(Guid userId, string name, string description, DateTime? targetDate, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                INSERT INTO dbo.ObjectifsPersonnels (Id, UtilisateurId, Nom, Description, DateCible, Statut)
                VALUES (@id, @uid, @nom, @desc, @target, 0);", conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@nom", name.Trim());
            cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(description) ? DBNull.Value : description.Trim());
            cmd.Parameters.AddWithValue("@target", (object)targetDate ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task UpdateStatusAsync(Guid userId, Guid goalId, int status, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                UPDATE dbo.ObjectifsPersonnels
                SET Statut = @status
                WHERE Id = @gid AND UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@gid", goalId);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@status", status);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task DeleteGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(ct);
            try
            {
                await using (var unlinkCmd = new SqlCommand(@"
                    DELETE to2
                    FROM dbo.TachesObjectifs to2
                    INNER JOIN dbo.ObjectifsPersonnels op ON to2.ObjectifId = op.Id
                    WHERE op.Id = @gid AND op.UtilisateurId = @uid;", conn, tx))
                {
                    unlinkCmd.Parameters.AddWithValue("@gid", goalId);
                    unlinkCmd.Parameters.AddWithValue("@uid", userId);
                    await unlinkCmd.ExecuteNonQueryAsync(ct);
                }

                await using (var delCmd = new SqlCommand(@"
                    DELETE FROM dbo.ObjectifsPersonnels
                    WHERE Id = @gid AND UtilisateurId = @uid;", conn, tx))
                {
                    delCmd.Parameters.AddWithValue("@gid", goalId);
                    delCmd.Parameters.AddWithValue("@uid", userId);
                    await delCmd.ExecuteNonQueryAsync(ct);
                }

                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}
