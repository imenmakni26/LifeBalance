using System;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LifeBalance.Tests
{
    public sealed class SqliteTestDbFactory : IDbContextFactory<LifeBalanceDbContext>, IAsyncDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly DbContextOptions<LifeBalanceDbContext> _options;

        public SqliteTestDbFactory()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            _options = new DbContextOptionsBuilder<LifeBalanceDbContext>()
                .UseSqlite(_connection)
                .Options;

            using var db = new LifeBalanceDbContext(_options);
            db.Database.EnsureCreated();
        }

        public LifeBalanceDbContext CreateDbContext() => new LifeBalanceDbContext(_options);

        public Task<LifeBalanceDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(CreateDbContext());

        public async Task<Guid> SeedUserAsync(string userName = "testuser", string email = "test@example.com")
        {
            await using var db = CreateDbContext();
            var id = Guid.NewGuid();
            db.Utilisateurs.Add(new UtilisateurEntity
            {
                Id = id,
                NomUtilisateur = userName,
                Email = email,
                MotDePasseHash = "hash",
                DateCreation = DateTimeOffset.UtcNow
            });
            await db.SaveChangesAsync();
            return id;
        }

        public ValueTask DisposeAsync()
        {
            _connection.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
