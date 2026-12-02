using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

namespace LifeBalance.Avalonia.Services
{
    public interface ITaskBoardService
    {
        Task<List<TaskBoardModel>> GetBoardsEnsuringDefaultAsync(Guid userId, CancellationToken ct = default);
        Task<TaskBoardModel> CreateBoardAsync(Guid userId, string name, string description = null, CancellationToken ct = default);
        Task<List<TaskColumnModel>> GetColumnsWithTasksAsync(Guid userId, Guid boardId, CancellationToken ct = default);
        Task AddColumnAsync(Guid userId, Guid boardId, string name, bool isCompleted = false, CancellationToken ct = default);
        Task<(bool Success, string Message)> DeleteCustomColumnAsync(Guid userId, Guid columnId, CancellationToken ct = default);
        Task AddTaskAsync(Guid userId, Guid columnId, string title, int priority, DateTime? dueDate = null, Guid? goalId = null, CancellationToken ct = default);
        Task UpdateTaskAsync(Guid userId, Guid taskId, string title, int priority, DateTime? dueDate = null, CancellationToken ct = default);
        Task DeleteTaskAsync(Guid userId, Guid taskId, CancellationToken ct = default);
        Task MoveTaskToColumnAsync(Guid userId, Guid taskId, Guid targetColumnId, CancellationToken ct = default);
        Task MoveOrReorderTaskAsync(Guid userId, Guid taskId, Guid targetColumnId, int? targetIndex = null, CancellationToken ct = default);
    }

    /// <summary>
    /// Manages Kanban boards, columns, and tasks with user-ownership checks and completion timestamps.
    /// </summary>
    public sealed class TaskBoardService : ITaskBoardService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public TaskBoardService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<TaskBoardModel>> GetBoardsEnsuringDefaultAsync(Guid userId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

            var boards = await ReadBoardsAsync(conn, userId, ct);
            if (boards.Count == 0)
            {
                var created = await CreateBoardInternalAsync(conn, userId, "Mon tableau Kanban", null, ct);
                boards.Add(created);
            }
            else
            {
                await EnsureStandardColumnsAsync(conn, boards[0].Id, ct);
            }

            return boards;
        }

        public async Task<TaskBoardModel> CreateBoardAsync(Guid userId, string name, string description = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Le nom du tableau est obligatoire.", nameof(name));

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            return await CreateBoardInternalAsync(conn, userId, name.Trim(), description?.Trim(), ct);
        }

        public async Task<List<TaskColumnModel>> GetColumnsWithTasksAsync(Guid userId, Guid boardId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            var columns = new List<TaskColumnModel>();

            await using (var cmd = new SqlCommand(@"
                SELECT c.Id, c.TableauId, c.Nom, c.Position, c.EstTerminee
                FROM dbo.ColonnesTaches c
                INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                WHERE c.TableauId = @bid AND tb.UtilisateurId = @uid
                ORDER BY c.Position;", conn))
            {
                cmd.Parameters.AddWithValue("@bid", boardId);
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    columns.Add(new TaskColumnModel
                    {
                        Id = reader.GetGuid(0),
                        BoardId = reader.GetGuid(1),
                        Name = reader.GetString(2),
                        Position = reader.GetInt32(3),
                        IsCompleted = reader.GetBoolean(4)
                    });
                }
            }

            if (columns.Count == 0)
                return columns;

            var columnMap = columns.ToDictionary(c => c.Id);

            await using (var cmd = new SqlCommand(@"
                SELECT t.Id, t.ColonneId, c.Nom, t.CategorieId, t.Titre, t.Description,
                       t.Priorite, t.DateEcheance, t.DureeEstimeeMinutes, t.Position,
                       t.DateCreation, t.DateCompletion,
                       (SELECT TOP 1 op.Nom
                        FROM dbo.TachesObjectifs to2
                        INNER JOIN dbo.ObjectifsPersonnels op ON to2.ObjectifId = op.Id
                        WHERE to2.TacheId = t.Id) AS GoalName
                FROM dbo.Taches t
                INNER JOIN dbo.ColonnesTaches c ON t.ColonneId = c.Id
                INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                WHERE c.TableauId = @bid AND tb.UtilisateurId = @uid
                ORDER BY t.Position, t.DateCreation;", conn))
            {
                cmd.Parameters.AddWithValue("@bid", boardId);
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    Guid colId = reader.GetGuid(1);
                    if (!columnMap.TryGetValue(colId, out var col))
                        continue;

                    col.Tasks.Add(new TaskItemModel
                    {
                        Id = reader.GetGuid(0),
                        ColumnId = colId,
                        ColumnName = reader.GetString(2),
                        CategoryId = reader.IsDBNull(3) ? null : reader.GetGuid(3),
                        Title = reader.GetString(4),
                        Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Priority = reader.GetInt32(6),
                        DueDate = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                        EstimatedDurationMinutes = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                        Position = reader.GetInt32(9),
                        CreatedAt = reader.GetDateTimeOffset(10),
                        CompletedAt = reader.IsDBNull(11) ? null : reader.GetDateTimeOffset(11),
                        LinkedGoalName = reader.IsDBNull(12) ? null : reader.GetString(12)
                    });
                }
            }

            return columns;
        }

        public async Task AddColumnAsync(Guid userId, Guid boardId, string name, bool isCompleted = false, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                IF EXISTS (SELECT 1 FROM dbo.TableauxTaches WHERE Id = @bid AND UtilisateurId = @uid)
                BEGIN
                    DECLARE @nextPos INT = COALESCE((SELECT MAX(Position) FROM dbo.ColonnesTaches WHERE TableauId = @bid), -1) + 1;
                    INSERT INTO dbo.ColonnesTaches (Id, TableauId, Nom, Position, EstTerminee)
                    VALUES (@id, @bid, @nom, @nextPos, @done);
                END", conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@bid", boardId);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@nom", name.Trim());
            cmd.Parameters.AddWithValue("@done", isCompleted);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task AddTaskAsync(Guid userId, Guid columnId, string title, int priority, DateTime? dueDate = null, Guid? goalId = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(title))
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(ct);
            try
            {
                Guid taskId = Guid.NewGuid();

                await using (var cmd = new SqlCommand(@"
                    IF EXISTS (
                        SELECT 1 FROM dbo.ColonnesTaches c
                        INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                        WHERE c.Id = @cid AND tb.UtilisateurId = @uid
                    )
                    BEGIN
                        DECLARE @nextPos INT = COALESCE((SELECT MAX(Position) FROM dbo.Taches WHERE ColonneId = @cid), 0) + 1;
                        DECLARE @isDone BIT = (SELECT EstTerminee FROM dbo.ColonnesTaches WHERE Id = @cid);
                        INSERT INTO dbo.Taches (Id, ColonneId, Titre, Priorite, DateEcheance, Position, DateCreation, DateCompletion)
                        VALUES (@tid, @cid, @titre, @prio, @due, @nextPos, @now, CASE WHEN @isDone = 1 THEN @now ELSE NULL END);
                    END", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@tid", taskId);
                    cmd.Parameters.AddWithValue("@cid", columnId);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@titre", title.Trim());
                    cmd.Parameters.AddWithValue("@prio", priority);
                    cmd.Parameters.AddWithValue("@due", (object)dueDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@now", DateTimeOffset.Now);
                    await cmd.ExecuteNonQueryAsync(ct);
                }

                if (goalId.HasValue)
                {
                    await using var linkCmd = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM dbo.ObjectifsPersonnels WHERE Id = @gid AND UtilisateurId = @uid)
                           AND EXISTS (SELECT 1 FROM dbo.Taches WHERE Id = @tid)
                        BEGIN
                            INSERT INTO dbo.TachesObjectifs (TacheId, ObjectifId) VALUES (@tid, @gid);
                        END", conn, tx);
                    linkCmd.Parameters.AddWithValue("@tid", taskId);
                    linkCmd.Parameters.AddWithValue("@gid", goalId.Value);
                    linkCmd.Parameters.AddWithValue("@uid", userId);
                    await linkCmd.ExecuteNonQueryAsync(ct);
                }

                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task UpdateTaskAsync(Guid userId, Guid taskId, string title, int priority, DateTime? dueDate = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(title))
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                UPDATE t
                SET t.Titre = @titre,
                    t.Priorite = @prio,
                    t.DateEcheance = @due
                FROM dbo.Taches t
                INNER JOIN dbo.ColonnesTaches c ON t.ColonneId = c.Id
                INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                WHERE t.Id = @tid AND tb.UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@tid", taskId);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@titre", title.Trim());
            cmd.Parameters.AddWithValue("@prio", priority);
            cmd.Parameters.AddWithValue("@due", (object)dueDate ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task DeleteTaskAsync(Guid userId, Guid taskId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                DELETE t
                FROM dbo.Taches t
                INNER JOIN dbo.ColonnesTaches c ON t.ColonneId = c.Id
                INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                WHERE t.Id = @tid AND tb.UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@tid", taskId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task MoveTaskToColumnAsync(Guid userId, Guid taskId, Guid targetColumnId, CancellationToken ct = default)
        {
            await MoveOrReorderTaskAsync(userId, taskId, targetColumnId, null, ct);
        }

        /// <summary>
        /// Moves a task to another column or reorders it within the same column,
        /// renumbering positions in affected columns inside a single SQL transaction.
        /// </summary>
        public async Task MoveOrReorderTaskAsync(
            Guid userId,
            Guid taskId,
            Guid targetColumnId,
            int? targetIndex = null,
            CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(ct);
            try
            {
                Guid sourceColumnId;
                await using (var srcCmd = new SqlCommand(@"
                    SELECT t.ColonneId
                    FROM dbo.Taches t
                    INNER JOIN dbo.ColonnesTaches c ON t.ColonneId = c.Id
                    INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                    WHERE t.Id = @tid AND tb.UtilisateurId = @uid;", conn, tx))
                {
                    srcCmd.Parameters.AddWithValue("@tid", taskId);
                    srcCmd.Parameters.AddWithValue("@uid", userId);
                    object res = await srcCmd.ExecuteScalarAsync(ct);
                    if (res == null)
                    {
                        await tx.RollbackAsync(ct);
                        return;
                    }
                    sourceColumnId = (Guid)res;
                }

                bool targetIsCompleted;
                await using (var tgtCmd = new SqlCommand(@"
                    SELECT c.EstTerminee
                    FROM dbo.ColonnesTaches c
                    INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                    WHERE c.Id = @cid AND tb.UtilisateurId = @uid;", conn, tx))
                {
                    tgtCmd.Parameters.AddWithValue("@cid", targetColumnId);
                    tgtCmd.Parameters.AddWithValue("@uid", userId);
                    object res = await tgtCmd.ExecuteScalarAsync(ct);
                    if (res == null)
                    {
                        await tx.RollbackAsync(ct);
                        return;
                    }
                    targetIsCompleted = (bool)res;
                }

                // Read ordered task IDs in target column (excluding the moved task)
                var targetTaskIds = new List<Guid>();
                await using (var listCmd = new SqlCommand(@"
                    SELECT Id FROM dbo.Taches
                    WHERE ColonneId = @cid AND Id <> @tid
                    ORDER BY Position, DateCreation;", conn, tx))
                {
                    listCmd.Parameters.AddWithValue("@cid", targetColumnId);
                    listCmd.Parameters.AddWithValue("@tid", taskId);
                    await using var reader = await listCmd.ExecuteReaderAsync(ct);
                    while (await reader.ReadAsync(ct))
                        targetTaskIds.Add(reader.GetGuid(0));
                }

                int insertAt = targetIndex.HasValue
                    ? Math.Max(0, Math.Min(targetIndex.Value, targetTaskIds.Count))
                    : targetTaskIds.Count;
                targetTaskIds.Insert(insertAt, taskId);

                // Update moved task's column & completion timestamp
                await using (var moveCmd = new SqlCommand(@"
                    UPDATE dbo.Taches
                    SET ColonneId = @targetCid,
                        DateCompletion = CASE WHEN @isDone = 1 THEN COALESCE(DateCompletion, @now) ELSE NULL END
                    WHERE Id = @tid;", conn, tx))
                {
                    moveCmd.Parameters.AddWithValue("@targetCid", targetColumnId);
                    moveCmd.Parameters.AddWithValue("@isDone", targetIsCompleted);
                    moveCmd.Parameters.AddWithValue("@now", DateTimeOffset.Now);
                    moveCmd.Parameters.AddWithValue("@tid", taskId);
                    await moveCmd.ExecuteNonQueryAsync(ct);
                }

                // Renumber positions in target column
                for (int i = 0; i < targetTaskIds.Count; i++)
                {
                    await using var posCmd = new SqlCommand(
                        "UPDATE dbo.Taches SET Position = @pos WHERE Id = @id;", conn, tx);
                    posCmd.Parameters.AddWithValue("@pos", i + 1);
                    posCmd.Parameters.AddWithValue("@id", targetTaskIds[i]);
                    await posCmd.ExecuteNonQueryAsync(ct);
                }

                // Renumber remaining tasks in source column if moved across columns
                if (sourceColumnId != targetColumnId)
                {
                    var sourceTaskIds = new List<Guid>();
                    await using (var srcListCmd = new SqlCommand(@"
                        SELECT Id FROM dbo.Taches
                        WHERE ColonneId = @cid
                        ORDER BY Position, DateCreation;", conn, tx))
                    {
                        srcListCmd.Parameters.AddWithValue("@cid", sourceColumnId);
                        await using var reader = await srcListCmd.ExecuteReaderAsync(ct);
                        while (await reader.ReadAsync(ct))
                            sourceTaskIds.Add(reader.GetGuid(0));
                    }

                    for (int i = 0; i < sourceTaskIds.Count; i++)
                    {
                        await using var posCmd = new SqlCommand(
                            "UPDATE dbo.Taches SET Position = @pos WHERE Id = @id;", conn, tx);
                        posCmd.Parameters.AddWithValue("@pos", i + 1);
                        posCmd.Parameters.AddWithValue("@id", sourceTaskIds[i]);
                        await posCmd.ExecuteNonQueryAsync(ct);
                    }
                }

                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        /// <summary>
        /// Deletes a custom column after safely moving any existing tasks to 'À faire'.
        /// Protected default columns ('À faire', 'En cours', 'Terminé'/'Terminée') cannot be deleted.
        /// </summary>
        public async Task<(bool Success, string Message)> DeleteCustomColumnAsync(
            Guid userId,
            Guid columnId,
            CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(ct);
            try
            {
                Guid boardId;
                string columnName;

                await using (var infoCmd = new SqlCommand(@"
                    SELECT c.TableauId, c.Nom
                    FROM dbo.ColonnesTaches c
                    INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                    WHERE c.Id = @cid AND tb.UtilisateurId = @uid;", conn, tx))
                {
                    infoCmd.Parameters.AddWithValue("@cid", columnId);
                    infoCmd.Parameters.AddWithValue("@uid", userId);
                    await using var reader = await infoCmd.ExecuteReaderAsync(ct);
                    if (!await reader.ReadAsync(ct))
                    {
                        await tx.RollbackAsync(ct);
                        return (false, "Colonne introuvable.");
                    }
                    boardId = reader.GetGuid(0);
                    columnName = reader.GetString(1);
                }

                if (string.Equals(columnName, "À faire", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(columnName, "En cours", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(columnName, "Terminé", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(columnName, "Terminée", StringComparison.OrdinalIgnoreCase))
                {
                    await tx.RollbackAsync(ct);
                    return (false, "Les colonnes par défaut (À faire, En cours, Terminé) ne peuvent pas être supprimées.");
                }

                // Locate 'À faire' column on the same board
                Guid fallbackColumnId = Guid.Empty;
                await using (var fbCmd = new SqlCommand(@"
                    SELECT TOP 1 Id
                    FROM dbo.ColonnesTaches
                    WHERE TableauId = @bid AND Id <> @cid
                    ORDER BY CASE WHEN LOWER(Nom) = N'à faire' THEN 0 ELSE 1 END, Position;", conn, tx))
                {
                    fbCmd.Parameters.AddWithValue("@bid", boardId);
                    fbCmd.Parameters.AddWithValue("@cid", columnId);
                    object res = await fbCmd.ExecuteScalarAsync(ct);
                    if (res == null)
                    {
                        await tx.RollbackAsync(ct);
                        return (false, "Impossible de trouver la colonne « À faire » pour déplacer les tâches.");
                    }
                    fallbackColumnId = (Guid)res;
                }

                // Move existing tasks to 'À faire'
                int movedCount = 0;
                var taskIds = new List<Guid>();
                await using (var tasksCmd = new SqlCommand(@"
                    SELECT Id FROM dbo.Taches WHERE ColonneId = @cid ORDER BY Position, DateCreation;", conn, tx))
                {
                    tasksCmd.Parameters.AddWithValue("@cid", columnId);
                    await using var reader = await tasksCmd.ExecuteReaderAsync(ct);
                    while (await reader.ReadAsync(ct))
                        taskIds.Add(reader.GetGuid(0));
                }

                if (taskIds.Count > 0)
                {
                    int maxPos = 0;
                    await using (var maxCmd = new SqlCommand(
                        "SELECT COALESCE(MAX(Position), 0) FROM dbo.Taches WHERE ColonneId = @fb;", conn, tx))
                    {
                        maxCmd.Parameters.AddWithValue("@fb", fallbackColumnId);
                        maxPos = Convert.ToInt32(await maxCmd.ExecuteScalarAsync(ct));
                    }

                    foreach (Guid tid in taskIds)
                    {
                        maxPos++;
                        await using var moveCmd = new SqlCommand(@"
                            UPDATE dbo.Taches
                            SET ColonneId = @fb, Position = @pos, DateCompletion = NULL
                            WHERE Id = @tid;", conn, tx);
                        moveCmd.Parameters.AddWithValue("@fb", fallbackColumnId);
                        moveCmd.Parameters.AddWithValue("@pos", maxPos);
                        moveCmd.Parameters.AddWithValue("@tid", tid);
                        await moveCmd.ExecuteNonQueryAsync(ct);
                        movedCount++;
                    }
                }

                // Delete the custom column
                await using (var delCmd = new SqlCommand(
                    "DELETE FROM dbo.ColonnesTaches WHERE Id = @cid;", conn, tx))
                {
                    delCmd.Parameters.AddWithValue("@cid", columnId);
                    await delCmd.ExecuteNonQueryAsync(ct);
                }

                await tx.CommitAsync(ct);
                return movedCount > 0
                    ? (true, $"Colonne « {columnName} » supprimée. {movedCount} tâche(s) déplacée(s) vers « À faire ».")
                    : (true, $"Colonne « {columnName} » supprimée.");
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        private static async Task<List<TaskBoardModel>> ReadBoardsAsync(SqlConnection conn, Guid userId, CancellationToken ct)
        {
            var list = new List<TaskBoardModel>();
            await using var cmd = new SqlCommand(@"
                SELECT Id, Nom, Description, DateCreation
                FROM dbo.TableauxTaches
                WHERE UtilisateurId = @uid
                ORDER BY DateCreation;", conn);
            cmd.Parameters.AddWithValue("@uid", userId);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new TaskBoardModel
                {
                    Id = reader.GetGuid(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                    CreatedAt = reader.GetDateTimeOffset(3)
                });
            }

            return list;
        }

        private static async Task<TaskBoardModel> CreateBoardInternalAsync(SqlConnection conn, Guid userId, string name, string description, CancellationToken ct)
        {
            var board = new TaskBoardModel
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                CreatedAt = DateTimeOffset.Now
            };

            await using (var cmd = new SqlCommand(@"
                INSERT INTO dbo.TableauxTaches (Id, UtilisateurId, Nom, Description, DateCreation)
                VALUES (@id, @uid, @nom, @desc, @created);", conn))
            {
                cmd.Parameters.AddWithValue("@id", board.Id);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@nom", board.Name);
                cmd.Parameters.AddWithValue("@desc", (object)board.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@created", board.CreatedAt);
                await cmd.ExecuteNonQueryAsync(ct);
            }

            await EnsureStandardColumnsAsync(conn, board.Id, ct);
            return board;
        }

        private static async Task EnsureStandardColumnsAsync(SqlConnection conn, Guid boardId, CancellationToken ct)
        {
            var existingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            await using (var cmd = new SqlCommand("SELECT Nom FROM dbo.ColonnesTaches WHERE TableauId = @bid;", conn))
            {
                cmd.Parameters.AddWithValue("@bid", boardId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                    existingNames.Add(reader.GetString(0));
            }

            (string Name, int Position, bool IsCompleted)[] defaults =
            {
                ("À faire", 0, false),
                ("En cours", 1, false),
                ("Terminée", 2, true)
            };

            foreach (var col in defaults)
            {
                if (existingNames.Contains(col.Name))
                    continue;

                await using var insertCmd = new SqlCommand(@"
                    INSERT INTO dbo.ColonnesTaches (Id, TableauId, Nom, Position, EstTerminee)
                    VALUES (@id, @bid, @nom, @pos, @done);", conn);
                insertCmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                insertCmd.Parameters.AddWithValue("@bid", boardId);
                insertCmd.Parameters.AddWithValue("@nom", col.Name);
                insertCmd.Parameters.AddWithValue("@pos", col.Position);
                insertCmd.Parameters.AddWithValue("@done", col.IsCompleted);
                await insertCmd.ExecuteNonQueryAsync(ct);
            }
        }
    }
}
