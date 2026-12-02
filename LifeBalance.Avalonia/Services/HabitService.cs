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
    public interface IHabitService
    {
        Task<List<HabitModel>> GetHabitsAsync(Guid userId, CancellationToken ct = default);
        Task AddHabitAsync(Guid userId, string name, int frequency, CancellationToken ct = default);
        Task<bool> ValidateTodayAsync(Guid userId, Guid habitId, CancellationToken ct = default);
        Task ToggleDayCompletionAsync(Guid userId, Guid habitId, DateTime date, CancellationToken ct = default);
        Task ToggleArchiveAsync(Guid userId, Guid habitId, CancellationToken ct = default);
        Task DeleteHabitAsync(Guid userId, Guid habitId, CancellationToken ct = default);
    }

    public sealed class HabitService : IHabitService
    {
        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public HabitService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<HabitModel>> GetHabitsAsync(Guid userId, CancellationToken ct = default)
        {
            DateTime today = DateTime.Today;
            int diffToMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            DateTime weekStart = today.AddDays(-diffToMonday);

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var entities = await db.Habitudes.AsNoTracking()
                .Where(h => h.UtilisateurId == userId)
                .Include(h => h.RealisationsHabitudes)
                .OrderByDescending(h => h.EstActive)
                .ThenBy(h => h.Nom)
                .ToListAsync(ct);

            var result = new List<HabitModel>(entities.Count);
            foreach (var h in entities)
            {
                var dates = h.RealisationsHabitudes.Select(r => r.RealiseLe.Date).ToHashSet();
                var model = new HabitModel
                {
                    Id = h.Id,
                    Name = h.Nom,
                    Description = h.Description,
                    Frequency = h.Frequence,
                    StartDate = h.DateDebut,
                    IsActive = h.EstActive,
                    TotalCompletions = dates.Count,
                    CompletedToday = dates.Contains(today)
                };

                for (int i = 0; i < 7; i++)
                    model.WeekCompletions[i] = dates.Contains(weekStart.AddDays(i));

                DateTime cursor = dates.Contains(today) ? today : today.AddDays(-1);
                int streak = 0;
                while (dates.Contains(cursor))
                {
                    streak++;
                    cursor = cursor.AddDays(-1);
                }
                model.CurrentStreak = streak;

                result.Add(model);
            }

            return result;
        }

        public async Task AddHabitAsync(Guid userId, string name, int frequency, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            db.Habitudes.Add(new HabitudeEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                Nom = name.Trim(),
                Frequence = frequency,
                DateDebut = DateTime.Today,
                EstActive = true
            });
            await db.SaveChangesAsync(ct);
        }

        public async Task<bool> ValidateTodayAsync(Guid userId, Guid habitId, CancellationToken ct = default)
        {
            DateTime today = DateTime.Today;
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            bool ownsHabit = await db.Habitudes.AnyAsync(h => h.Id == habitId && h.UtilisateurId == userId, ct);
            if (!ownsHabit)
                return false;

            bool alreadyDone = await db.RealisationsHabitudes
                .AnyAsync(r => r.HabitudeId == habitId && r.RealiseLe == today, ct);
            if (alreadyDone)
                return false;

            db.RealisationsHabitudes.Add(new RealisationHabitudeEntity
            {
                Id = Guid.NewGuid(),
                HabitudeId = habitId,
                RealiseLe = today
            });
            await db.SaveChangesAsync(ct);
            return true;
        }

        public async Task ToggleDayCompletionAsync(Guid userId, Guid habitId, DateTime date, CancellationToken ct = default)
        {
            DateTime day = date.Date;
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            bool ownsHabit = await db.Habitudes.AnyAsync(h => h.Id == habitId && h.UtilisateurId == userId, ct);
            if (!ownsHabit)
                return;

            var existing = await db.RealisationsHabitudes
                .FirstOrDefaultAsync(r => r.HabitudeId == habitId && r.RealiseLe == day, ct);

            if (existing != null)
            {
                db.RealisationsHabitudes.Remove(existing);
            }
            else
            {
                db.RealisationsHabitudes.Add(new RealisationHabitudeEntity
                {
                    Id = Guid.NewGuid(),
                    HabitudeId = habitId,
                    RealiseLe = day
                });
            }

            await db.SaveChangesAsync(ct);
        }

        public async Task ToggleArchiveAsync(Guid userId, Guid habitId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var habit = await db.Habitudes.FirstOrDefaultAsync(h => h.Id == habitId && h.UtilisateurId == userId, ct);
            if (habit == null)
                return;

            habit.EstActive = !habit.EstActive;
            await db.SaveChangesAsync(ct);
        }

        public async Task DeleteHabitAsync(Guid userId, Guid habitId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var habit = await db.Habitudes.FirstOrDefaultAsync(h => h.Id == habitId && h.UtilisateurId == userId, ct);
            if (habit == null)
                return;

            db.Habitudes.Remove(habit);
            await db.SaveChangesAsync(ct);
        }
    }
}
