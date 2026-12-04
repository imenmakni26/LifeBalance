using LifeBalance.Avalonia.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LifeBalance.Avalonia.Data
{
    /// <summary>
    /// Entity Framework Core DbContext mapping all 16 LifeBalanceDB tables.
    /// </summary>
    public sealed class LifeBalanceDbContext : DbContext
    {
        public LifeBalanceDbContext(DbContextOptions<LifeBalanceDbContext> options)
            : base(options)
        {
        }

        public DbSet<UtilisateurEntity> Utilisateurs => Set<UtilisateurEntity>();
        public DbSet<CategorieEntity> Categories => Set<CategorieEntity>();
        public DbSet<CompteFinancierEntity> ComptesFinanciers => Set<CompteFinancierEntity>();
        public DbSet<TransactionFinanciereEntity> TransactionsFinancieres => Set<TransactionFinanciereEntity>();
        public DbSet<BudgetEntity> Budgets => Set<BudgetEntity>();
        public DbSet<ObjectifEpargneEntity> ObjectifsEpargne => Set<ObjectifEpargneEntity>();
        public DbSet<ContributionEpargneEntity> ContributionsEpargne => Set<ContributionEpargneEntity>();
        public DbSet<PaiementPlanifieEntity> PaiementsPlanifies => Set<PaiementPlanifieEntity>();
        public DbSet<EnregistrementIdempotenceEntity> EnregistrementsIdempotence => Set<EnregistrementIdempotenceEntity>();
        public DbSet<TableauTachesEntity> TableauxTaches => Set<TableauTachesEntity>();
        public DbSet<ColonneTachesEntity> ColonnesTaches => Set<ColonneTachesEntity>();
        public DbSet<TacheEntity> Taches => Set<TacheEntity>();
        public DbSet<ObjectifPersonnelEntity> ObjectifsPersonnels => Set<ObjectifPersonnelEntity>();
        public DbSet<TacheObjectifEntity> TachesObjectifs => Set<TacheObjectifEntity>();
        public DbSet<HabitudeEntity> Habitudes => Set<HabitudeEntity>();
        public DbSet<RealisationHabitudeEntity> RealisationsHabitudes => Set<RealisationHabitudeEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompteFinancierEntity>(e =>
            {
                e.Property(x => x.SoldeInitial).HasColumnType("decimal(18,3)");
                e.HasOne(x => x.Utilisateur)
                    .WithMany(u => u.ComptesFinanciers)
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CategorieEntity>(e =>
            {
                e.HasIndex(x => new { x.UtilisateurId, x.Nom, x.TypeCategorie }).IsUnique();
                e.HasOne(x => x.Utilisateur)
                    .WithMany(u => u.Categories)
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TransactionFinanciereEntity>(e =>
            {
                e.Property(x => x.Montant).HasColumnType("decimal(18,3)");
                e.HasOne(x => x.CompteFinancier)
                    .WithMany(c => c.TransactionsFinancieres)
                    .HasForeignKey(x => x.CompteFinancierId)
                    .OnDelete(DeleteBehavior.NoAction);
                e.HasOne(x => x.Categorie)
                    .WithMany(c => c.TransactionsFinancieres)
                    .HasForeignKey(x => x.CategorieId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<BudgetEntity>(e =>
            {
                e.Property(x => x.MontantLimite).HasColumnType("decimal(18,3)");
                e.HasOne(x => x.Utilisateur)
                    .WithMany(u => u.Budgets)
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Categorie)
                    .WithMany(c => c.Budgets)
                    .HasForeignKey(x => x.CategorieId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ObjectifEpargneEntity>(e =>
            {
                e.Property(x => x.MontantCible).HasColumnType("decimal(18,3)");
                e.HasOne(x => x.Utilisateur)
                    .WithMany(u => u.ObjectifsEpargne)
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ContributionEpargneEntity>(e =>
            {
                e.Property(x => x.Montant).HasColumnType("decimal(18,3)");
                e.HasOne(x => x.ObjectifEpargne)
                    .WithMany(o => o.ContributionsEpargne)
                    .HasForeignKey(x => x.ObjectifEpargneId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Transaction)
                    .WithMany()
                    .HasForeignKey(x => x.TransactionId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<PaiementPlanifieEntity>(e =>
            {
                e.Property(x => x.Montant).HasColumnType("decimal(18,3)");
                e.Property(x => x.VersionLigne).IsRowVersion();
                e.HasOne(x => x.Utilisateur)
                    .WithMany(u => u.PaiementsPlanifies)
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Categorie)
                    .WithMany(c => c.PaiementsPlanifies)
                    .HasForeignKey(x => x.CategorieId)
                    .OnDelete(DeleteBehavior.NoAction);
                e.HasOne(x => x.Transaction)
                    .WithMany()
                    .HasForeignKey(x => x.TransactionId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<EnregistrementIdempotenceEntity>(e =>
            {
                e.HasIndex(x => new { x.UtilisateurId, x.Operation, x.Cle }).IsUnique();
                e.HasOne(x => x.Utilisateur)
                    .WithMany()
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TableauTachesEntity>(e =>
            {
                e.HasOne(x => x.Utilisateur)
                    .WithMany(u => u.TableauxTaches)
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ColonneTachesEntity>(e =>
            {
                e.HasOne(x => x.TableauTaches)
                    .WithMany(t => t.ColonnesTaches)
                    .HasForeignKey(x => x.TableauId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TacheEntity>(e =>
            {
                e.HasOne(x => x.ColonneTaches)
                    .WithMany(c => c.Taches)
                    .HasForeignKey(x => x.ColonneId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Categorie)
                    .WithMany(c => c.Taches)
                    .HasForeignKey(x => x.CategorieId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ObjectifPersonnelEntity>(e =>
            {
                e.HasOne(x => x.Utilisateur)
                    .WithMany(u => u.ObjectifsPersonnels)
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TacheObjectifEntity>(e =>
            {
                e.HasKey(x => new { x.TacheId, x.ObjectifId });
                e.HasOne(x => x.Tache)
                    .WithMany(t => t.TachesObjectifs)
                    .HasForeignKey(x => x.TacheId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.ObjectifPersonnel)
                    .WithMany(o => o.TachesObjectifs)
                    .HasForeignKey(x => x.ObjectifId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<HabitudeEntity>(e =>
            {
                e.HasOne(x => x.Utilisateur)
                    .WithMany(u => u.Habitudes)
                    .HasForeignKey(x => x.UtilisateurId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RealisationHabitudeEntity>(e =>
            {
                e.HasIndex(x => new { x.HabitudeId, x.RealiseLe }).IsUnique();
                e.HasOne(x => x.Habitude)
                    .WithMany(h => h.RealisationsHabitudes)
                    .HasForeignKey(x => x.HabitudeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
