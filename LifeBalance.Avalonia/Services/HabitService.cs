using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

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
        private readonly ISqlConnectionFactory _connectionFactory;

        public HabitService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<HabitModel>> GetHabitsAsync(Guid userId, CancellationToken ct = default)
        {
            var habits = new List<HabitModel>();
            DateTime today = DateTime.Today;
            int diffToMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            DateTime weekStart = today.AddDays(-diffToMonday);

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

            await using (var cmd = new SqlCommand(@"
                SELECT Id, Nom, Description, Frequence, DateDebut, EstActive
                FROM dbo.Habitudes
                WHERE UtilisateurId = @uid
                ORDER BY EstActive DESC, Nom;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    habits.Add(new HabitModel
                    {
                        Id = reader.GetGuid(0),
                        Name = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Frequency = reader.GetInt32(3),
                        StartDate = reader.GetDateTime(4),
                        IsActive = reader.GetBoolean(5)
                    });
                }
            }

            if (habits.Count == 0)
                return habits;

            var completionsByHabit = new Dictionary<Guid, HashSet<DateTime>>();
            await using (var cmd = new SqlCommand(@"
                SELECT rh.HabitudeId, rh.RealiseLe
                FROM dbo.RealisationsHabitudes rh
                INNER JOIN dbo.Habitudes h ON rh.HabitudeId = h.Id
                WHERE h.UtilisateurId = @uid;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    Guid habitId = reader.GetGuid(0);
                    DateTime date = reader.GetDateTime(1).Date;
                    if (!completionsByHabit.TryGetValue(habitId, out var set))
                    {
                        set = new HashSet<DateTime>();
                        completionsByHabit[habitId] = set;
                    }
                    set.Add(date);
                }
            }

            foreach (var habit in habits)
            {
                if (!completionsByHabit.TryGetValue(habit.Id, out var dates))
                    continue;

                habit.TotalCompletions = dates.Count;
                habit.CompletedToday = dates.Contains(today);

                for (int i = 0; i < 7; i++)
                {
                    habit.WeekCompletions[i] = dates.Contains(weekStart.AddDays(i));
                }

                DateTime cursor = dates.Contains(today) ? today : today.AddDays(-1);
                int streak = 0;
                while (dates.Contains(cursor))
                {
                    streak++;
                    cursor = cursor.AddDays(-1);
                }
                habit.CurrentStreak = streak;
            }

            return habits;
        }

        public async Task AddHabitAsync(Guid userId, string name, int frequency, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Habitudes (Id, UtilisateurId, Nom, Frequence, DateDebut, EstActive)
                VALUES (@id, @uid, @nom, @freq, @start, 1);", conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@nom", name.Trim());
            cmd.Parameters.AddWithValue("@freq", frequency);
            cmd.Parameters.AddWithValue("@start", DateTime.Today);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task<bool> ValidateTodayAsync(Guid userId, Guid habitId, CancellationToken ct = default)
        {
            DateTime today = DateTime.Today;
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

            await using var checkCmd = new SqlCommand(@"
                SELECT COUNT(1)
                FROM dbo.RealisationsHabitudes rh
                INNER JOIN dbo.Habitudes h ON rh.HabitudeId = h.Id
                WHERE rh.HabitudeId = @hid AND h.UtilisateurId = @uid AND rh.RealiseLe = @day;", conn);
            checkCmd.Parameters.AddWithValue("@hid", habitId);
            checkCmd.Parameters.AddWithValue("@uid", userId);
            checkCmd.Parameters.AddWithValue("@day", today);

            if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync(ct)) > 0)
                return false;

            await using var insertCmd = new SqlCommand(@"
                IF EXISTS (SELECT 1 FROM dbo.Habitudes WHERE Id = @hid AND UtilisateurId = @uid)
                BEGIN
                    INSERT INTO dbo.RealisationsHabitudes (Id, HabitudeId, RealiseLe)
                    VALUES (@id, @hid, @day);
                END", conn);
            insertCmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            insertCmd.Parameters.AddWithValue("@hid", habitId);
            insertCmd.Parameters.AddWithValue("@uid", userId);
            insertCmd.Parameters.AddWithValue("@day", today);
            await insertCmd.ExecuteNonQueryAsync(ct);

            return true;
        }

        public async Task ToggleDayCompletionAsync(Guid userId, Guid habitId, DateTime date, CancellationToken ct = default)
        {
            DateTime day = date.Date;
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

            await using var delCmd = new SqlCommand(@"
                DELETE rh
                FROM dbo.RealisationsHabitudes rh
                INNER JOIN dbo.Habitudes h ON rh.HabitudeId = h.Id
                WHERE rh.HabitudeId = @hid AND h.UtilisateurId = @uid AND rh.RealiseLe = @day;", conn);
            delCmd.Parameters.AddWithValue("@hid", habitId);
            delCmd.Parameters.AddWithValue("@uid", userId);
            delCmd.Parameters.AddWithValue("@day", day);
            int affected = await delCmd.ExecuteNonQueryAsync(ct);

            if (affected == 0)
            {
                await using var insertCmd = new SqlCommand(@"
                    IF EXISTS (SELECT 1 FROM dbo.Habitudes WHERE Id = @hid AND UtilisateurId = @uid)
                    BEGIN
                        INSERT INTO dbo.RealisationsHabitudes (Id, HabitudeId, RealiseLe)
                        VALUES (@id, @hid, @day);
                    END", conn);
                insertCmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                insertCmd.Parameters.AddWithValue("@hid", habitId);
                insertCmd.Parameters.AddWithValue("@uid", userId);
                insertCmd.Parameters.AddWithValue("@day", day);
                await insertCmd.ExecuteNonQueryAsync(ct);
            }
        }

        public async Task ToggleArchiveAsync(Guid userId, Guid habitId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                UPDATE dbo.Habitudes
                SET EstActive = CASE WHEN EstActive = 1 THEN 0 ELSE 1 END
                WHERE Id = @hid AND UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@hid", habitId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task DeleteHabitAsync(Guid userId, Guid habitId, CancellationToken ct = default)
        {
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                DELETE FROM dbo.Habitudes
                WHERE Id = @hid AND UtilisateurId = @uid;", conn);
            cmd.Parameters.AddWithValue("@hid", habitId);
            cmd.Parameters.AddWithValue("@uid", userId);
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }
}
