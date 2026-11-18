using LifeBalance.Models;
using LifeBalance.Models.Finance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Configuration;
using System.Linq;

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
            var cs = ConfigurationManager.ConnectionStrings["LifeBalanceConnection"];
            if (cs == null)
                throw new InvalidOperationException(
                    "Chaîne de connexion 'LifeBalanceConnection' introuvable dans App.config du projet de démarrage.");
            _connectionString = cs.ConnectionString;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<FinancialAccount> FinancialAccounts { get; set; }
        public DbSet<FinancialTransaction> FinancialTransactions { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<PlannedPayment> PlannedPayments { get; set; }
        public DbSet<SavingsGoal> SavingsGoals { get; set; }
        public DbSet<SavingsContribution> SavingsContributions { get; set; }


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

            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
            modelBuilder.Entity<PlannedPayment>().HasIndex(p => p.TransactionId).IsUnique();
            modelBuilder.Entity<SavingsContribution>().HasIndex(c => c.TransactionId).IsUnique();

            modelBuilder.Entity<FinancialTransaction>().HasIndex(t => new { t.FinancialAccountId, t.TransactionDate });
            modelBuilder.Entity<FinancialTransaction>().HasIndex(t => new { t.CategoryId, t.TransactionDate });
            modelBuilder.Entity<PlannedPayment>().HasIndex(p => new { p.UserId, p.Status, p.DueDate });

            foreach (var property in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(e => e.GetProperties())
                         .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("numeric(18,3)");
            }

            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<SavingsContribution>()
                .HasOne(c => c.SavingsGoal)
                .WithMany(g => g.Contributions)
                .HasForeignKey(c => c.SavingsGoalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}