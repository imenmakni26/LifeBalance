using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace LifeBalance.Avalonia.Data
{
    public interface ISqlConnectionFactory
    {
        Task<SqlConnection> CreateOpenConnectionAsync(CancellationToken ct = default);
    }

    /// <summary>
    /// Creates open SQL Server connections using appsettings.json configuration.
    /// </summary>
    public sealed class SqlConnectionFactory : ISqlConnectionFactory
    {
        private const string DefaultConnectionString =
            "Server=localhost;Database=LifeBalanceDB;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

        private readonly string _connectionString;

        public SqlConnectionFactory()
        {
            _connectionString = LoadConnectionString();
        }

        public async Task<SqlConnection> CreateOpenConnectionAsync(CancellationToken ct = default)
        {
            var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(ct);
            return connection;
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
                // Fallback to default local SQL Server connection string if config is unreadable.
            }

            return DefaultConnectionString;
        }
    }
}
