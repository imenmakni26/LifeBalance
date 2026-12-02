using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeBalance.Avalonia.Models.Entities
{
    [Table("Utilisateurs", Schema = "dbo")]
    public class UtilisateurEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string NomUtilisateur { get; set; }
        public string NomUtilisateurNormalise { get; set; }
        public string Email { get; set; }
        public string EmailNormalise { get; set; }
        public bool EmailConfirme { get; set; }
        public string HashMotDePasse { get; set; }
        public string JetonsSecurite { get; set; }
        public string JetonsConcurrence { get; set; }
        public string NumeroTelephone { get; set; }
        public bool TelephoneConfirme { get; set; }
        public bool AuthentificationDeuxFacteurs { get; set; }
        public DateTimeOffset? FinVerrouillage { get; set; }
        public bool VerrouillageActif { get; set; }
        public int NombreEchecsAcces { get; set; }

        public ICollection<CategorieEntity> Categories { get; set; } = new List<CategorieEntity>();
        public ICollection<CompteFinancierEntity> ComptesFinanciers { get; set; } = new List<CompteFinancierEntity>();
        public ICollection<BudgetEntity> Budgets { get; set; } = new List<BudgetEntity>();
        public ICollection<HabitudeEntity> Habitudes { get; set; } = new List<HabitudeEntity>();
        public ICollection<ObjectifEpargneEntity> ObjectifsEpargne { get; set; } = new List<ObjectifEpargneEntity>();
        public ICollection<ObjectifPersonnelEntity> ObjectifsPersonnels { get; set; } = new List<ObjectifPersonnelEntity>();
        public ICollection<TableauTachesEntity> TableauxTaches { get; set; } = new List<TableauTachesEntity>();
        public ICollection<PaiementPlanifieEntity> PaiementsPlanifies { get; set; } = new List<PaiementPlanifieEntity>();
    }

    [Table("Categories", Schema = "dbo")]
    public class CategorieEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public string Nom { get; set; }
        public int TypeCategorie { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
        public ICollection<BudgetEntity> Budgets { get; set; } = new List<BudgetEntity>();
        public ICollection<TransactionFinanciereEntity> TransactionsFinancieres { get; set; } = new List<TransactionFinanciereEntity>();
        public ICollection<PaiementPlanifieEntity> PaiementsPlanifies { get; set; } = new List<PaiementPlanifieEntity>();
        public ICollection<TacheEntity> Taches { get; set; } = new List<TacheEntity>();
    }

    [Table("ComptesFinanciers", Schema = "dbo")]
    public class CompteFinancierEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public string Nom { get; set; }
        public int TypeCompte { get; set; }
        public decimal SoldeInitial { get; set; }
        public string Devise { get; set; }
        public bool EstArchive { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
        public ICollection<TransactionFinanciereEntity> TransactionsFinancieres { get; set; } = new List<TransactionFinanciereEntity>();
    }

    [Table("TransactionsFinancieres", Schema = "dbo")]
    public class TransactionFinanciereEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CompteFinancierId { get; set; }
        public Guid CategorieId { get; set; }
        public int Type { get; set; }
        public decimal Montant { get; set; }
        public string Description { get; set; }
        public DateTime DateTransaction { get; set; }
        public DateTimeOffset DateCreation { get; set; }

        public CompteFinancierEntity CompteFinancier { get; set; }
        public CategorieEntity Categorie { get; set; }
    }

    [Table("Budgets", Schema = "dbo")]
    public class BudgetEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public Guid? CategorieId { get; set; }
        public decimal MontantLimite { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
        public CategorieEntity Categorie { get; set; }
    }

    [Table("ObjectifsEpargne", Schema = "dbo")]
    public class ObjectifEpargneEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public decimal MontantCible { get; set; }
        public DateTime? DateLimite { get; set; }
        public DateTimeOffset DateCreation { get; set; }
        public int Statut { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
        public ICollection<ContributionEpargneEntity> ContributionsEpargne { get; set; } = new List<ContributionEpargneEntity>();
    }

    [Table("ContributionsEpargne", Schema = "dbo")]
    public class ContributionEpargneEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ObjectifEpargneId { get; set; }
        public decimal Montant { get; set; }
        public DateTime DateContribution { get; set; }
        public string Note { get; set; }
        public Guid? TransactionId { get; set; }

        public ObjectifEpargneEntity ObjectifEpargne { get; set; }
        public TransactionFinanciereEntity Transaction { get; set; }
    }

    [Table("PaiementsPlanifies", Schema = "dbo")]
    public class PaiementPlanifieEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public Guid CategorieId { get; set; }
        public string Nom { get; set; }
        public decimal Montant { get; set; }
        public DateTime DateEcheance { get; set; }
        public int Statut { get; set; }
        public Guid? TransactionId { get; set; }

        [Timestamp]
        public byte[] VersionLigne { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
        public CategorieEntity Categorie { get; set; }
        public TransactionFinanciereEntity Transaction { get; set; }
    }

    [Table("EnregistrementsIdempotence", Schema = "dbo")]
    public class EnregistrementIdempotenceEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public string Operation { get; set; }
        public string Cle { get; set; }
        public string EmpreinteRequete { get; set; }
        public int CodeStatutReponse { get; set; }
        public string CorpsReponse { get; set; }
        public DateTimeOffset DateCreation { get; set; }
        public DateTimeOffset DateExpiration { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
    }

    [Table("TableauxTaches", Schema = "dbo")]
    public class TableauTachesEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public DateTimeOffset DateCreation { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
        public ICollection<ColonneTachesEntity> ColonnesTaches { get; set; } = new List<ColonneTachesEntity>();
    }

    [Table("ColonnesTaches", Schema = "dbo")]
    public class ColonneTachesEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid TableauId { get; set; }
        public string Nom { get; set; }
        public int Position { get; set; }
        public bool EstTerminee { get; set; }

        public TableauTachesEntity TableauTaches { get; set; }
        public ICollection<TacheEntity> Taches { get; set; } = new List<TacheEntity>();
    }

    [Table("Taches", Schema = "dbo")]
    public class TacheEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ColonneId { get; set; }
        public Guid? CategorieId { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }
        public int Priorite { get; set; }
        public DateTime? DateEcheance { get; set; }
        public int? DureeEstimeeMinutes { get; set; }
        public int Position { get; set; }
        public DateTimeOffset DateCreation { get; set; }
        public DateTimeOffset? DateCompletion { get; set; }

        public ColonneTachesEntity ColonneTaches { get; set; }
        public CategorieEntity Categorie { get; set; }
        public ICollection<TacheObjectifEntity> TachesObjectifs { get; set; } = new List<TacheObjectifEntity>();
    }

    [Table("ObjectifsPersonnels", Schema = "dbo")]
    public class ObjectifPersonnelEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public DateTime? DateCible { get; set; }
        public int Statut { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
        public ICollection<TacheObjectifEntity> TachesObjectifs { get; set; } = new List<TacheObjectifEntity>();
    }

    [Table("TachesObjectifs", Schema = "dbo")]
    public class TacheObjectifEntity
    {
        public Guid TacheId { get; set; }
        public Guid ObjectifId { get; set; }

        public TacheEntity Tache { get; set; }
        public ObjectifPersonnelEntity ObjectifPersonnel { get; set; }
    }

    [Table("Habitudes", Schema = "dbo")]
    public class HabitudeEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public int Frequence { get; set; }
        public DateTime DateDebut { get; set; }
        public bool EstActive { get; set; }

        public UtilisateurEntity Utilisateur { get; set; }
        public ICollection<RealisationHabitudeEntity> RealisationsHabitudes { get; set; } = new List<RealisationHabitudeEntity>();
    }

    [Table("RealisationsHabitudes", Schema = "dbo")]
    public class RealisationHabitudeEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid HabitudeId { get; set; }
        public DateTime RealiseLe { get; set; }

        public HabitudeEntity Habitude { get; set; }
    }
}
