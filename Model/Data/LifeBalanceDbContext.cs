using Life_alanceModel;
using Microsoft.EntityFrameworkCore;

namespace Model.Data
{
    public class LifeBalanceDbContext : DbContext
    {
        private readonly string _connectionString;

        public LifeBalanceDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public LifeBalanceDbContext()
        {
            _connectionString = "Host=localhost;Port=5432;Database=lifebalance_db;Username=postgres;Password=admin123";
        }

        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(_connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();
        }
    }
}