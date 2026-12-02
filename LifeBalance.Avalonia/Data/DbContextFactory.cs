using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace LifeBalance.Avalonia.Data
{
    public interface ILifeBalanceDbContextFactory
    {
        Task<LifeBalanceDbContext> CreateDbContextAsync(CancellationToken ct = default);
    }

    /// <summary>
    /// Creates short-lived LifeBalanceDbContext instances configured from appsettings.json.
    /// </summary>
    public sealed class LifeBalanceDbContextFactory : ILifeBalanceDbContextFactory
    {
        private const string DefaultConnectionString =
            "Server=localhost;Database=LifeBalanceDB;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

        private readonly DbContextOptions<LifeBalanceDbContext> _options;

        public LifeBalanceDbContextFactory()
        {
            string connectionString = LoadConnectionString();
            _options = new DbContextOptionsBuilder<LifeBalanceDbContext>()
                .UseSqlServer(connectionString)
                .Options;
        }

        public Task<LifeBalanceDbContext> CreateDbContextAsync(CancellationToken ct = default)
        {
            return Task.FromResult(new LifeBalanceDbContext(_options));
        }

        private static string LoadConnectionString()
        {
            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (!File.Exists(path))
                    return DefaultConnectionString;

                string json = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var connStrings) &&
                    connStrings.TryGetProperty("LifeBalanceDB", out var dbConn))
                {
                    string value = dbConn.GetString();
                    if (!string.IsNullOrWhiteSpace(value))
                        return value;
                }
            }
            catch
            {
                // Fallback to default local SQL Server connection string.
            }

            return DefaultConnectionString;
        }
    }
}
