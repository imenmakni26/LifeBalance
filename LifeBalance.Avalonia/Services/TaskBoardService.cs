using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Models.Entities;
using Microsoft.EntityFrameworkCore;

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
        Task UpdateTaskAsync(Guid userId, Guid taskId, string title, int priority, DateTime? dueDate = null, Guid? goalId = null, bool updateGoalLink = false, CancellationToken ct = default);
        Task DeleteTaskAsync(Guid userId, Guid taskId, CancellationToken ct = default);
        Task MoveTaskToColumnAsync(Guid userId, Guid taskId, Guid targetColumnId, CancellationToken ct = default);
        Task MoveOrReorderTaskAsync(Guid userId, Guid taskId, Guid targetColumnId, int? targetIndex = null, CancellationToken ct = default);
    }

    public sealed class TaskBoardService : ITaskBoardService
    {
        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public TaskBoardService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<TaskBoardModel>> GetBoardsEnsuringDefaultAsync(Guid userId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var boards = await db.TableauxTaches.AsNoTracking()
                .Where(tb => tb.UtilisateurId == userId)
                .OrderBy(tb => tb.DateCreation)
                .Select(tb => new TaskBoardModel
                {
                    Id = tb.Id,
                    Name = tb.Nom,
                    Description = tb.Description,
                    CreatedAt = tb.DateCreation
                })
                .ToListAsync(ct);

            if (boards.Count == 0)
            {
                var created = await CreateBoardInternalAsync(db, userId, "Mon tableau Kanban", null, ct);
                boards.Add(created);
            }
            else
            {
                await EnsureStandardColumnsAsync(db, boards[0].Id, ct);
            }

            return boards;
        }

        public async Task<TaskBoardModel> CreateBoardAsync(Guid userId, string name, string description = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Le nom du tableau est obligatoire.", nameof(name));

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            return await CreateBoardInternalAsync(db, userId, name.Trim(), description?.Trim(), ct);
        }

        public async Task<List<TaskColumnModel>> GetColumnsWithTasksAsync(Guid userId, Guid boardId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var columns = await db.ColonnesTaches.AsNoTracking()
                .Where(c => c.TableauId == boardId && c.TableauTaches.UtilisateurId == userId)
                .OrderBy(c => c.Position)
                .Select(c => new TaskColumnModel
                {
                    Id = c.Id,
                    BoardId = c.TableauId,
                    Name = c.Nom,
                    Position = c.Position,
                    IsCompleted = c.EstTerminee
                })
                .ToListAsync(ct);

            if (columns.Count == 0)
                return columns;

            // Normalize duplicate completed columns at the database/service level
            var completedCols = columns.Where(c => c.IsCompleted).ToList();
            if (completedCols.Count > 1)
            {
                await NormalizeDuplicateCompletedColumnsAsync(db, boardId, ct);
                columns = await db.ColonnesTaches.AsNoTracking()
                    .Where(c => c.TableauId == boardId && c.TableauTaches.UtilisateurId == userId)
                    .OrderBy(c => c.Position)
                    .Select(c => new TaskColumnModel
                    {
                        Id = c.Id,
                        BoardId = c.TableauId,
                        Name = c.Nom,
                        Position = c.Position,
                        IsCompleted = c.EstTerminee
                    })
                    .ToListAsync(ct);
            }

            foreach (var col in columns)
            {
                col.Status = col.IsCompleted
                    ? TaskColumnStatus.Completed
                    : (string.Equals(col.Name, "En cours", StringComparison.OrdinalIgnoreCase)
                        ? TaskColumnStatus.InProgress
                        : TaskColumnStatus.Todo);
            }

            var tasks = await db.Taches.AsNoTracking()
                .Where(t => t.ColonneTaches.TableauId == boardId && t.ColonneTaches.TableauTaches.UtilisateurId == userId)
                .OrderBy(t => t.Position)
                .ThenBy(t => t.DateCreation)
                .Select(t => new TaskItemModel
                {
                    Id = t.Id,
                    ColumnId = t.ColonneId,
                    ColumnName = t.ColonneTaches.Nom,
                    CategoryId = t.CategorieId,
                    Title = t.Titre,
                    Description = t.Description,
                    Priority = t.Priorite,
                    DueDate = t.DateEcheance,
                    EstimatedDurationMinutes = t.DureeEstimeeMinutes,
                    Position = t.Position,
                    CreatedAt = t.DateCreation,
                    CompletedAt = t.DateCompletion,
                    LinkedGoalName = t.TachesObjectifs.Select(to => to.ObjectifPersonnel.Nom).FirstOrDefault()
                })
                .ToListAsync(ct);

            var map = columns.ToDictionary(c => c.Id);
            foreach (var task in tasks)
            {
                if (map.TryGetValue(task.ColumnId, out var col))
                    col.Tasks.Add(task);
            }

            return columns;
        }

        public async Task AddColumnAsync(Guid userId, Guid boardId, string name, bool isCompleted = false, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            bool ownsBoard = await db.TableauxTaches.AnyAsync(tb => tb.Id == boardId && tb.UtilisateurId == userId, ct);
            if (!ownsBoard)
                return;

            int maxPos = await db.ColonnesTaches
                .Where(c => c.TableauId == boardId)
                .Select(c => (int?)c.Position)
                .MaxAsync(ct) ?? -1;

            db.ColonnesTaches.Add(new ColonneTachesEntity
            {
                Id = Guid.NewGuid(),
                TableauId = boardId,
                Nom = name.Trim(),
                Position = maxPos + 1,
                EstTerminee = isCompleted
            });
            await db.SaveChangesAsync(ct);
        }

        public async Task<(bool Success, string Message)> DeleteCustomColumnAsync(Guid userId, Guid columnId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            try
            {
                var column = await db.ColonnesTaches
                    .FirstOrDefaultAsync(c => c.Id == columnId && c.TableauTaches.UtilisateurId == userId, ct);
                if (column == null)
                {
                    await tx.RollbackAsync(ct);
                    return (false, "Colonne introuvable.");
                }

                if (IsProtectedColumnName(column.Nom))
                {
                    await tx.RollbackAsync(ct);
                    return (false, "Les colonnes par défaut (À faire, En cours, Terminé) ne peuvent pas être supprimées.");
                }

                var siblingColumns = await db.ColonnesTaches
                    .Where(c => c.TableauId == column.TableauId && c.Id != column.Id)
                    .OrderBy(c => c.Position)
                    .ToListAsync(ct);

                var fallback = siblingColumns.FirstOrDefault(c => string.Equals(c.Nom, "À faire", StringComparison.OrdinalIgnoreCase))
                    ?? siblingColumns.FirstOrDefault();

                if (fallback == null)
                {
                    await tx.RollbackAsync(ct);
                    return (false, "Impossible de trouver la colonne « À faire » pour déplacer les tâches.");
                }

                var tasksToMove = await db.Taches
                    .Where(t => t.ColonneId == column.Id)
                    .OrderBy(t => t.Position)
                    .ThenBy(t => t.DateCreation)
                    .ToListAsync(ct);

                int nextPos = (await db.Taches
                    .Where(t => t.ColonneId == fallback.Id)
                    .Select(t => (int?)t.Position)
                    .MaxAsync(ct)) ?? 0;

                foreach (var t in tasksToMove)
                {
                    nextPos++;
                    t.ColonneId = fallback.Id;
                    t.Position = nextPos;
                    t.DateCompletion = null;
                }

                db.ColonnesTaches.Remove(column);
                await db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                return tasksToMove.Count > 0
                    ? (true, $"Colonne « {column.Nom} » supprimée. {tasksToMove.Count} tâche(s) déplacée(s) vers « À faire ».")
                    : (true, $"Colonne « {column.Nom} » supprimée.");
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task AddTaskAsync(Guid userId, Guid columnId, string title, int priority, DateTime? dueDate = null, Guid? goalId = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(title))
                return;

            string trimmedTitle = title.Trim();
            if (trimmedTitle.Length > 200)
                trimmedTitle = trimmedTitle.Substring(0, 200);

            if (!Enum.IsDefined(typeof(TaskPriority), priority))
                priority = (int)TaskPriority.Medium;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var column = await db.ColonnesTaches
                .FirstOrDefaultAsync(c => c.Id == columnId && c.TableauTaches.UtilisateurId == userId, ct);
            if (column == null)
                return;

            int maxPos = await db.Taches
                .Where(t => t.ColonneId == columnId)
                .Select(t => (int?)t.Position)
                .MaxAsync(ct) ?? 0;

            var now = DateTimeOffset.Now;
            var task = new TacheEntity
            {
                Id = Guid.NewGuid(),
                ColonneId = columnId,
                Titre = trimmedTitle,
                Priorite = priority,
                DateEcheance = dueDate?.Date,
                Position = maxPos + 1,
                DateCreation = now,
                DateCompletion = column.EstTerminee ? now : null
            };
            db.Taches.Add(task);

            if (goalId.HasValue)
            {
                bool ownsGoal = await db.ObjectifsPersonnels.AnyAsync(g => g.Id == goalId.Value && g.UtilisateurId == userId, ct);
                if (ownsGoal)
                {
                    db.TachesObjectifs.Add(new TacheObjectifEntity
                    {
                        TacheId = task.Id,
                        ObjectifId = goalId.Value
                    });
                }
            }

            await db.SaveChangesAsync(ct);
        }

        public async Task UpdateTaskAsync(Guid userId, Guid taskId, string title, int priority, DateTime? dueDate = null, Guid? goalId = null, bool updateGoalLink = false, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(title))
                return;

            string trimmedTitle = title.Trim();
            if (trimmedTitle.Length > 200)
                trimmedTitle = trimmedTitle.Substring(0, 200);

            if (!Enum.IsDefined(typeof(TaskPriority), priority))
                priority = (int)TaskPriority.Medium;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var task = await db.Taches
                .Include(t => t.TachesObjectifs)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.ColonneTaches.TableauTaches.UtilisateurId == userId, ct);
            if (task == null)
                return;

            task.Titre = trimmedTitle;
            task.Priorite = priority;
            task.DateEcheance = dueDate?.Date;

            if (updateGoalLink)
            {
                db.TachesObjectifs.RemoveRange(task.TachesObjectifs);
                if (goalId.HasValue)
                {
                    bool ownsGoal = await db.ObjectifsPersonnels.AnyAsync(g => g.Id == goalId.Value && g.UtilisateurId == userId, ct);
                    if (ownsGoal)
                    {
                        db.TachesObjectifs.Add(new TacheObjectifEntity
                        {
                            TacheId = task.Id,
                            ObjectifId = goalId.Value
                        });
                    }
                }
            }

            await db.SaveChangesAsync(ct);
        }

        public async Task DeleteTaskAsync(Guid userId, Guid taskId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var task = await db.Taches
                .FirstOrDefaultAsync(t => t.Id == taskId && t.ColonneTaches.TableauTaches.UtilisateurId == userId, ct);
            if (task == null)
                return;

            db.Taches.Remove(task);
            await db.SaveChangesAsync(ct);
        }

        public Task MoveTaskToColumnAsync(Guid userId, Guid taskId, Guid targetColumnId, CancellationToken ct = default)
        {
            return MoveOrReorderTaskAsync(userId, taskId, targetColumnId, null, ct);
        }

        public async Task MoveOrReorderTaskAsync(Guid userId, Guid taskId, Guid targetColumnId, int? targetIndex = null, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            try
            {
                var task = await db.Taches
                    .Include(t => t.ColonneTaches)
                    .FirstOrDefaultAsync(t => t.Id == taskId && t.ColonneTaches.TableauTaches.UtilisateurId == userId, ct);
                var targetColumn = await db.ColonnesTaches
                    .FirstOrDefaultAsync(c => c.Id == targetColumnId && c.TableauTaches.UtilisateurId == userId, ct);

                if (task == null || targetColumn == null || task.ColonneTaches.TableauId != targetColumn.TableauId)
                {
                    await tx.RollbackAsync(ct);
                    return;
                }

                Guid sourceColumnId = task.ColonneId;

                var targetTasks = await db.Taches
                    .Where(t => t.ColonneId == targetColumnId && t.Id != taskId)
                    .OrderBy(t => t.Position)
                    .ThenBy(t => t.DateCreation)
                    .ToListAsync(ct);

                int insertAt = targetIndex.HasValue
                    ? Math.Max(0, Math.Min(targetIndex.Value, targetTasks.Count))
                    : targetTasks.Count;
                targetTasks.Insert(insertAt, task);

                task.ColonneId = targetColumnId;
                task.DateCompletion = targetColumn.EstTerminee ? (task.DateCompletion ?? DateTimeOffset.Now) : null;

                for (int i = 0; i < targetTasks.Count; i++)
                    targetTasks[i].Position = i + 1;

                if (sourceColumnId != targetColumnId)
                {
                    var sourceTasks = await db.Taches
                        .Where(t => t.ColonneId == sourceColumnId && t.Id != taskId)
                        .OrderBy(t => t.Position)
                        .ThenBy(t => t.DateCreation)
                        .ToListAsync(ct);

                    for (int i = 0; i < sourceTasks.Count; i++)
                        sourceTasks[i].Position = i + 1;
                }

                await db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        private static async Task<TaskBoardModel> CreateBoardInternalAsync(LifeBalanceDbContext db, Guid userId, string name, string description, CancellationToken ct)
        {
            var boardEntity = new TableauTachesEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                Nom = name,
                Description = description,
                DateCreation = DateTimeOffset.Now
            };
            db.TableauxTaches.Add(boardEntity);
            await db.SaveChangesAsync(ct);

            await EnsureStandardColumnsAsync(db, boardEntity.Id, ct);

            return new TaskBoardModel
            {
                Id = boardEntity.Id,
                Name = boardEntity.Nom,
                Description = boardEntity.Description,
                CreatedAt = boardEntity.DateCreation
            };
        }

        private static async Task EnsureStandardColumnsAsync(LifeBalanceDbContext db, Guid boardId, CancellationToken ct)
        {
            var existingNames = await db.ColonnesTaches.AsNoTracking()
                .Where(c => c.TableauId == boardId)
                .Select(c => c.Nom)
                .ToListAsync(ct);

            var set = new HashSet<string>(existingNames, StringComparer.OrdinalIgnoreCase);
            (string Name, int Position, bool IsCompleted)[] defaults =
            {
                ("À faire", 0, false),
                ("En cours", 1, false),
                ("Terminée", 2, true)
            };

            bool added = false;
            foreach (var col in defaults)
            {
                if (set.Contains(col.Name))
                    continue;
                if (col.IsCompleted && set.Contains("Terminé"))
                    continue;

                db.ColonnesTaches.Add(new ColonneTachesEntity
                {
                    Id = Guid.NewGuid(),
                    TableauId = boardId,
                    Nom = col.Name,
                    Position = col.Position,
                    EstTerminee = col.IsCompleted
                });
                added = true;
            }

            if (added)
                await db.SaveChangesAsync(ct);
        }

        private static bool IsProtectedColumnName(string name) =>
            string.Equals(name, "À faire", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(name, "En cours", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(name, "Terminé", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(name, "Terminée", StringComparison.OrdinalIgnoreCase);

        private static async Task NormalizeDuplicateCompletedColumnsAsync(LifeBalanceDbContext db, Guid boardId, CancellationToken ct)
        {
            var completedCols = await db.ColonnesTaches
                .Where(c => c.TableauId == boardId && c.EstTerminee)
                .OrderBy(c => c.Position)
                .ToListAsync(ct);

            if (completedCols.Count <= 1)
                return;

            var primary = completedCols.FirstOrDefault(c => string.Equals(c.Nom, "Terminé", StringComparison.OrdinalIgnoreCase))
                          ?? completedCols[0];
            var duplicates = completedCols.Where(c => c.Id != primary.Id).ToList();

            int maxPos = await db.Taches
                .Where(t => t.ColonneId == primary.Id)
                .Select(t => (int?)t.Position)
                .MaxAsync(ct) ?? 0;

            foreach (var dup in duplicates)
            {
                var dupTasks = await db.Taches
                    .Where(t => t.ColonneId == dup.Id)
                    .OrderBy(t => t.Position)
                    .ToListAsync(ct);

                foreach (var t in dupTasks)
                {
                    t.ColonneId = primary.Id;
                    t.Position = ++maxPos;
                    t.DateCompletion ??= DateTimeOffset.Now;
                }

                db.ColonnesTaches.Remove(dup);
            }

            await db.SaveChangesAsync(ct);
        }
    }
}
