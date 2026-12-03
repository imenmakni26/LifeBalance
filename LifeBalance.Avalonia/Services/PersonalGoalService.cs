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
    public interface IPersonalGoalService
    {
        Task<List<PersonalGoalModel>> GetGoalsAsync(Guid userId, CancellationToken ct = default);
        Task AddGoalAsync(Guid userId, string name, string description, DateTime? targetDate, CancellationToken ct = default);
        Task UpdateStatusAsync(Guid userId, Guid goalId, int status, CancellationToken ct = default);
        Task DeleteGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default);
        Task<List<GoalTaskLinkItem>> GetTasksForGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default);
        Task SetTaskGoalLinkAsync(Guid userId, Guid goalId, Guid taskId, bool isLinked, CancellationToken ct = default);
    }

    public sealed class PersonalGoalService : IPersonalGoalService
    {
        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public PersonalGoalService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<PersonalGoalModel>> GetGoalsAsync(Guid userId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            return await db.ObjectifsPersonnels.AsNoTracking()
                .Where(op => op.UtilisateurId == userId)
                .OrderBy(op => op.Statut)
                .ThenBy(op => op.DateCible)
                .ThenBy(op => op.Nom)
                .Select(op => new PersonalGoalModel
                {
                    Id = op.Id,
                    Name = op.Nom,
                    Description = op.Description,
                    TargetDate = op.DateCible,
                    Status = op.Statut,
                    LinkedTasksCount = op.TachesObjectifs.Count
                })
                .ToListAsync(ct);
        }

        public async Task AddGoalAsync(Guid userId, string name, string description, DateTime? targetDate, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            db.ObjectifsPersonnels.Add(new ObjectifPersonnelEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                Nom = name.Trim(),
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                DateCible = targetDate,
                Statut = 0
            });
            await db.SaveChangesAsync(ct);
        }

        public async Task UpdateStatusAsync(Guid userId, Guid goalId, int status, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var goal = await db.ObjectifsPersonnels
                .FirstOrDefaultAsync(op => op.Id == goalId && op.UtilisateurId == userId, ct);
            if (goal == null)
                return;

            goal.Statut = status;
            await db.SaveChangesAsync(ct);
        }

        public async Task DeleteGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var goal = await db.ObjectifsPersonnels
                .Include(op => op.TachesObjectifs)
                .FirstOrDefaultAsync(op => op.Id == goalId && op.UtilisateurId == userId, ct);
            if (goal == null)
                return;

            db.TachesObjectifs.RemoveRange(goal.TachesObjectifs);
            db.ObjectifsPersonnels.Remove(goal);
            await db.SaveChangesAsync(ct);
        }

        public async Task<List<GoalTaskLinkItem>> GetTasksForGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var linkedTaskIds = await db.TachesObjectifs.AsNoTracking()
                .Where(to => to.ObjectifId == goalId && to.ObjectifPersonnel.UtilisateurId == userId)
                .Select(to => to.TacheId)
                .ToListAsync(ct);

            var linkedSet = linkedTaskIds.ToHashSet();

            var tasks = await db.Taches.AsNoTracking()
                .Where(t => t.ColonneTaches.TableauTaches.UtilisateurId == userId)
                .OrderBy(t => t.ColonneTaches.Position)
                .ThenBy(t => t.Titre)
                .Select(t => new
                {
                    t.Id,
                    t.Titre,
                    ColumnName = t.ColonneTaches.Nom
                })
                .ToListAsync(ct);

            return tasks.Select(t => new GoalTaskLinkItem
            {
                TaskId = t.Id,
                Title = t.Titre,
                ColumnName = t.ColumnName,
                IsLinked = linkedSet.Contains(t.Id)
            }).ToList();
        }

        public async Task SetTaskGoalLinkAsync(Guid userId, Guid goalId, Guid taskId, bool isLinked, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            bool ownsGoal = await db.ObjectifsPersonnels.AnyAsync(g => g.Id == goalId && g.UtilisateurId == userId, ct);
            bool ownsTask = await db.Taches.AnyAsync(t => t.Id == taskId && t.ColonneTaches.TableauTaches.UtilisateurId == userId, ct);
            if (!ownsGoal || !ownsTask)
                return;

            var existing = await db.TachesObjectifs
                .FirstOrDefaultAsync(to => to.ObjectifId == goalId && to.TacheId == taskId, ct);

            if (isLinked && existing == null)
            {
                db.TachesObjectifs.Add(new TacheObjectifEntity
                {
                    ObjectifId = goalId,
                    TacheId = taskId
                });
                await db.SaveChangesAsync(ct);
            }
            else if (!isLinked && existing != null)
            {
                db.TachesObjectifs.Remove(existing);
                await db.SaveChangesAsync(ct);
            }
        }
    }
}
