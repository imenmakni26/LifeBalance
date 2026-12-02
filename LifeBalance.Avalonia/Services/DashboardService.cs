using System;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

namespace LifeBalance.Avalonia.Services
{
    public interface IDashboardService
    {
        Task<DashboardSummaryModel> GetSummaryAsync(Guid userId, CancellationToken ct = default);
    }

    public sealed class DashboardService : IDashboardService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public DashboardService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<DashboardSummaryModel> GetSummaryAsync(Guid userId, CancellationToken ct = default)
        {
            var summary = new DashboardSummaryModel();
            DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

            // 1. Active tasks count
            await using (var cmd = new SqlCommand(@"
                SELECT COUNT(1)
                FROM dbo.Taches t
                INNER JOIN dbo.ColonnesTaches c ON t.ColonneId = c.Id
                INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                WHERE tb.UtilisateurId = @uid AND t.DateCompletion IS NULL;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                summary.ActiveTasksCount = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
            }

            // 2. Active habits count
            await using (var cmd = new SqlCommand(@"
                SELECT COUNT(1)
                FROM dbo.Habitudes
                WHERE UtilisateurId = @uid AND EstActive = 1;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                summary.ActiveHabitsCount = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
            }

            // 3. Active accounts & total balance (InitialBalance + Income - Expense)
            await using (var cmd = new SqlCommand(@"
                SELECT
                    COUNT(DISTINCT cf.Id),
                    COALESCE(SUM(cf.SoldeInitial), 0)
                    + COALESCE((
                        SELECT SUM(CASE WHEN tr.Type = 0 THEN tr.Montant ELSE -tr.Montant END)
                        FROM dbo.TransactionsFinancieres tr
                        INNER JOIN dbo.ComptesFinanciers cf2 ON tr.CompteFinancierId = cf2.Id
                        WHERE cf2.UtilisateurId = @uid AND cf2.EstArchive = 0
                    ), 0)
                FROM dbo.ComptesFinanciers cf
                WHERE cf.UtilisateurId = @uid AND cf.EstArchive = 0;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                if (await reader.ReadAsync(ct))
                {
                    summary.ActiveAccountsCount = reader.GetInt32(0);
                    summary.TotalBalance = reader.GetDecimal(1);
                }
            }

            // 4. Monthly income & expenses
            await using (var cmd = new SqlCommand(@"
                SELECT
                    tr.Type,
                    COUNT(1),
                    COALESCE(SUM(tr.Montant), 0)
                FROM dbo.TransactionsFinancieres tr
                INNER JOIN dbo.ComptesFinanciers cf ON tr.CompteFinancierId = cf.Id
                WHERE cf.UtilisateurId = @uid
                  AND tr.DateTransaction >= @start AND tr.DateTransaction <= @end
                GROUP BY tr.Type;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@start", monthStart);
                cmd.Parameters.AddWithValue("@end", monthEnd);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    int type = reader.GetInt32(0);
                    int count = reader.GetInt32(1);
                    decimal total = reader.GetDecimal(2);
                    if (type == 0)
                    {
                        summary.MonthlyIncomeCount = count;
                        summary.MonthlyIncome = total;
                    }
                    else
                    {
                        summary.MonthlyExpenseCount = count;
                        summary.MonthlyExpense = total;
                    }
                }
            }

            // 5. Cumulative savings & active savings goals count
            await using (var cmd = new SqlCommand(@"
                SELECT
                    (SELECT COUNT(1) FROM dbo.ObjectifsEpargne WHERE UtilisateurId = @uid AND Statut = 0),
                    COALESCE((
                        SELECT SUM(ce.Montant)
                        FROM dbo.ContributionsEpargne ce
                        INNER JOIN dbo.ObjectifsEpargne oe ON ce.ObjectifEpargneId = oe.Id
                        WHERE oe.UtilisateurId = @uid
                    ), 0);", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                if (await reader.ReadAsync(ct))
                {
                    summary.ActiveSavingsGoalsCount = reader.GetInt32(0);
                    summary.TotalSavings = reader.GetDecimal(1);
                }
            }

            // 6. Current budgets (with consumed computed from FinancialTransactions)
            await using (var cmd = new SqlCommand(@"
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
                ORDER BY b.DateDebut DESC;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    summary.CurrentBudgets.Add(new BudgetModel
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
                summary.ActiveBudgetsCount = summary.CurrentBudgets.Count;
            }

            // 7. Savings goals
            await using (var cmd = new SqlCommand(@"
                SELECT oe.Id, oe.Nom, oe.Description, oe.MontantCible, oe.DateLimite, oe.DateCreation, oe.Statut,
                       COALESCE(SUM(ce.Montant), 0) AS Cumul
                FROM dbo.ObjectifsEpargne oe
                LEFT JOIN dbo.ContributionsEpargne ce ON ce.ObjectifEpargneId = oe.Id
                WHERE oe.UtilisateurId = @uid
                GROUP BY oe.Id, oe.Nom, oe.Description, oe.MontantCible, oe.DateLimite, oe.DateCreation, oe.Statut
                ORDER BY oe.DateCreation DESC;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    summary.SavingsGoals.Add(new SavingsGoalModel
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
            }

            // 8. Recent tasks (top 10)
            await using (var cmd = new SqlCommand(@"
                SELECT TOP 10 t.Id, t.ColonneId, c.Nom, t.Titre, t.Priorite, t.DateEcheance, t.DateCreation, t.DateCompletion
                FROM dbo.Taches t
                INNER JOIN dbo.ColonnesTaches c ON t.ColonneId = c.Id
                INNER JOIN dbo.TableauxTaches tb ON c.TableauId = tb.Id
                WHERE tb.UtilisateurId = @uid
                ORDER BY t.DateCreation DESC;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    summary.RecentTasks.Add(new TaskItemModel
                    {
                        Id = reader.GetGuid(0),
                        ColumnId = reader.GetGuid(1),
                        ColumnName = reader.GetString(2),
                        Title = reader.GetString(3),
                        Priority = reader.GetInt32(4),
                        DueDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                        CreatedAt = reader.GetDateTimeOffset(6),
                        CompletedAt = reader.IsDBNull(7) ? null : reader.GetDateTimeOffset(7)
                    });
                }
            }

            // 9. Recent transactions (top 5)
            await using (var cmd = new SqlCommand(@"
                SELECT TOP 5 tr.Id, tr.CompteFinancierId, cf.Nom, tr.CategorieId, cat.Nom,
                       tr.Type, tr.Montant, tr.Description, tr.DateTransaction, tr.DateCreation
                FROM dbo.TransactionsFinancieres tr
                INNER JOIN dbo.ComptesFinanciers cf ON tr.CompteFinancierId = cf.Id
                INNER JOIN dbo.Categories cat ON tr.CategorieId = cat.Id
                WHERE cf.UtilisateurId = @uid
                ORDER BY tr.DateTransaction DESC, tr.DateCreation DESC;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    summary.RecentTransactions.Add(new FinancialTransactionModel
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
            }

            // 10. Upcoming planned payments (top 4)
            await using (var cmd = new SqlCommand(@"
                SELECT TOP 4 pp.Id, pp.CategorieId, cat.Nom, pp.Nom, pp.Montant, pp.DateEcheance, pp.Statut, pp.TransactionId
                FROM dbo.PaiementsPlanifies pp
                INNER JOIN dbo.Categories cat ON pp.CategorieId = cat.Id
                WHERE pp.UtilisateurId = @uid AND pp.Statut = 0
                ORDER BY pp.DateEcheance ASC;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    summary.UpcomingPayments.Add(new PlannedPaymentModel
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
            }

            return summary;
        }
    }
}
