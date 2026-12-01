-- LifeBalance Database Creation Script
-- Generated from LifeBalanceModel.edmx

USE [master];
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'LifeBalanceDB')
BEGIN
    CREATE DATABASE [LifeBalanceDB];
END
GO

USE [LifeBalanceDB];
GO

-- =============================================
-- Table: Utilisateurs
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Utilisateurs]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Utilisateurs] (
        [Id]                              UNIQUEIDENTIFIER NOT NULL,
        [NomUtilisateur]                  NVARCHAR(256)    NULL,
        [NomUtilisateurNormalise]         NVARCHAR(256)    NULL,
        [Email]                           NVARCHAR(256)    NULL,
        [EmailNormalise]                  NVARCHAR(256)    NULL,
        [EmailConfirme]                   BIT              NOT NULL,
        [HashMotDePasse]                  NVARCHAR(MAX)    NULL,
        [JetonsSecurite]                  NVARCHAR(MAX)    NULL,
        [JetonsConcurrence]              NVARCHAR(MAX)    NULL,
        [NumeroTelephone]                 NVARCHAR(MAX)    NULL,
        [TelephoneConfirme]              BIT              NOT NULL,
        [AuthentificationDeuxFacteurs]   BIT              NOT NULL,
        [FinVerrouillage]                DATETIMEOFFSET(7) NULL,
        [VerrouillageActif]              BIT              NOT NULL,
        [NombreEchecsAcces]              INT              NOT NULL,
        CONSTRAINT [PK_Utilisateurs] PRIMARY KEY ([Id])
    );
END
GO

-- =============================================
-- Table: Categories
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Categories] (
        [Id]              UNIQUEIDENTIFIER NOT NULL,
        [UtilisateurId]   UNIQUEIDENTIFIER NOT NULL,
        [Nom]             NVARCHAR(100)    NOT NULL,
        [TypeCategorie]   INT              NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Categories_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: ComptesFinanciers
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ComptesFinanciers]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[ComptesFinanciers] (
        [Id]              UNIQUEIDENTIFIER NOT NULL,
        [UtilisateurId]   UNIQUEIDENTIFIER NOT NULL,
        [Nom]             NVARCHAR(100)    NOT NULL,
        [TypeCompte]      INT              NOT NULL,
        [SoldeInitial]    DECIMAL(18, 3)   NOT NULL,
        [Devise]          NVARCHAR(3)      NOT NULL,
        [EstArchive]      BIT              NOT NULL,
        CONSTRAINT [PK_ComptesFinanciers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ComptesFinanciers_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: Budgets
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Budgets]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Budgets] (
        [Id]              UNIQUEIDENTIFIER NOT NULL,
        [UtilisateurId]   UNIQUEIDENTIFIER NOT NULL,
        [CategorieId]     UNIQUEIDENTIFIER NULL,
        [MontantLimite]   DECIMAL(18, 3)   NOT NULL,
        [DateDebut]       DATE             NOT NULL,
        [DateFin]         DATE             NOT NULL,
        CONSTRAINT [PK_Budgets] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Budgets_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Budgets_Categories_CategorieId] FOREIGN KEY ([CategorieId])
            REFERENCES [dbo].[Categories] ([Id])
    );
END
GO

-- =============================================
-- Table: TransactionsFinancieres
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TransactionsFinancieres]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[TransactionsFinancieres] (
        [Id]                  UNIQUEIDENTIFIER  NOT NULL,
        [CompteFinancierId]   UNIQUEIDENTIFIER  NOT NULL,
        [CategorieId]         UNIQUEIDENTIFIER  NOT NULL,
        [Type]                INT               NOT NULL,
        [Montant]             DECIMAL(18, 3)    NOT NULL,
        [Description]         NVARCHAR(250)     NOT NULL,
        [DateTransaction]     DATE              NOT NULL,
        [DateCreation]        DATETIMEOFFSET(7)  NOT NULL,
        CONSTRAINT [PK_TransactionsFinancieres] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TransactionsFinancieres_ComptesFinanciers_CompteFinancierId] FOREIGN KEY ([CompteFinancierId])
            REFERENCES [dbo].[ComptesFinanciers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_TransactionsFinancieres_Categories_CategorieId] FOREIGN KEY ([CategorieId])
            REFERENCES [dbo].[Categories] ([Id])
    );
END
GO

-- =============================================
-- Table: ObjectifsEpargne
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ObjectifsEpargne]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[ObjectifsEpargne] (
        [Id]              UNIQUEIDENTIFIER  NOT NULL,
        [UtilisateurId]   UNIQUEIDENTIFIER  NOT NULL,
        [Nom]             NVARCHAR(150)     NOT NULL,
        [Description]     NVARCHAR(MAX)     NULL,
        [MontantCible]    DECIMAL(18, 3)    NOT NULL,
        [DateLimite]      DATE              NULL,
        [DateCreation]    DATETIMEOFFSET(7)  NOT NULL,
        [Statut]          INT               NOT NULL,
        CONSTRAINT [PK_ObjectifsEpargne] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ObjectifsEpargne_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: ContributionsEpargne
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ContributionsEpargne]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[ContributionsEpargne] (
        [Id]                  UNIQUEIDENTIFIER NOT NULL,
        [ObjectifEpargneId]   UNIQUEIDENTIFIER NOT NULL,
        [Montant]             DECIMAL(18, 3)   NOT NULL,
        [DateContribution]    DATE             NOT NULL,
        [Note]                NVARCHAR(250)    NULL,
        [TransactionId]       UNIQUEIDENTIFIER NULL,
        CONSTRAINT [PK_ContributionsEpargne] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ContributionsEpargne_ObjectifsEpargne_ObjectifEpargneId] FOREIGN KEY ([ObjectifEpargneId])
            REFERENCES [dbo].[ObjectifsEpargne] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ContributionsEpargne_TransactionsFinancieres_TransactionId] FOREIGN KEY ([TransactionId])
            REFERENCES [dbo].[TransactionsFinancieres] ([Id])
    );
END
GO

-- =============================================
-- Table: EnregistrementsIdempotence
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EnregistrementsIdempotence]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[EnregistrementsIdempotence] (
        [Id]                  UNIQUEIDENTIFIER  NOT NULL,
        [UtilisateurId]       UNIQUEIDENTIFIER  NOT NULL,
        [Operation]           NVARCHAR(100)     NOT NULL,
        [Cle]                 NVARCHAR(100)     NOT NULL,
        [EmpreinteRequete]    NVARCHAR(64)      NOT NULL,
        [CodeStatutReponse]   INT               NOT NULL,
        [CorpsReponse]        NVARCHAR(MAX)     NOT NULL,
        [DateCreation]        DATETIMEOFFSET(7)  NOT NULL,
        [DateExpiration]      DATETIMEOFFSET(7)  NOT NULL,
        CONSTRAINT [PK_EnregistrementsIdempotence] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EnregistrementsIdempotence_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: Habitudes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Habitudes]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Habitudes] (
        [Id]              UNIQUEIDENTIFIER NOT NULL,
        [UtilisateurId]   UNIQUEIDENTIFIER NOT NULL,
        [Nom]             NVARCHAR(150)    NOT NULL,
        [Description]     NVARCHAR(MAX)    NULL,
        [Frequence]       INT              NOT NULL,
        [DateDebut]       DATE             NOT NULL,
        [EstActive]       BIT              NOT NULL,
        CONSTRAINT [PK_Habitudes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Habitudes_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: RealisationsHabitudes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RealisationsHabitudes]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[RealisationsHabitudes] (
        [Id]           UNIQUEIDENTIFIER NOT NULL,
        [HabitudeId]   UNIQUEIDENTIFIER NOT NULL,
        [RealiseLe]    DATE             NOT NULL,
        CONSTRAINT [PK_RealisationsHabitudes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RealisationsHabitudes_Habitudes_HabitudeId] FOREIGN KEY ([HabitudeId])
            REFERENCES [dbo].[Habitudes] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: ObjectifsPersonnels
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ObjectifsPersonnels]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[ObjectifsPersonnels] (
        [Id]              UNIQUEIDENTIFIER NOT NULL,
        [UtilisateurId]   UNIQUEIDENTIFIER NOT NULL,
        [Nom]             NVARCHAR(150)    NOT NULL,
        [Description]     NVARCHAR(MAX)    NULL,
        [DateCible]       DATE             NULL,
        [Statut]          INT              NOT NULL,
        CONSTRAINT [PK_ObjectifsPersonnels] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ObjectifsPersonnels_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: PaiementsPlanifies
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PaiementsPlanifies]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[PaiementsPlanifies] (
        [Id]              UNIQUEIDENTIFIER  NOT NULL,
        [UtilisateurId]   UNIQUEIDENTIFIER  NOT NULL,
        [CategorieId]     UNIQUEIDENTIFIER  NOT NULL,
        [Nom]             NVARCHAR(150)     NOT NULL,
        [Montant]         DECIMAL(18, 3)    NOT NULL,
        [DateEcheance]    DATE              NOT NULL,
        [Statut]          INT               NOT NULL,
        [TransactionId]   UNIQUEIDENTIFIER  NULL,
        [VersionLigne]    ROWVERSION        NOT NULL,
        CONSTRAINT [PK_PaiementsPlanifies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PaiementsPlanifies_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PaiementsPlanifies_Categories_CategorieId] FOREIGN KEY ([CategorieId])
            REFERENCES [dbo].[Categories] ([Id]),
        CONSTRAINT [FK_PaiementsPlanifies_TransactionsFinancieres_TransactionId] FOREIGN KEY ([TransactionId])
            REFERENCES [dbo].[TransactionsFinancieres] ([Id])
    );
END
GO

-- =============================================
-- Table: TableauxTaches
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TableauxTaches]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[TableauxTaches] (
        [Id]              UNIQUEIDENTIFIER  NOT NULL,
        [UtilisateurId]   UNIQUEIDENTIFIER  NOT NULL,
        [Nom]             NVARCHAR(150)     NOT NULL,
        [Description]     NVARCHAR(MAX)     NULL,
        [DateCreation]    DATETIMEOFFSET(7)  NOT NULL,
        CONSTRAINT [PK_TableauxTaches] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TableauxTaches_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId])
            REFERENCES [dbo].[Utilisateurs] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: ColonnesTaches
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ColonnesTaches]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[ColonnesTaches] (
        [Id]           UNIQUEIDENTIFIER NOT NULL,
        [TableauId]    UNIQUEIDENTIFIER NOT NULL,
        [Nom]          NVARCHAR(100)    NOT NULL,
        [Position]     INT              NOT NULL,
        [EstTerminee]  BIT              NOT NULL,
        CONSTRAINT [PK_ColonnesTaches] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ColonnesTaches_TableauxTaches_TableauId] FOREIGN KEY ([TableauId])
            REFERENCES [dbo].[TableauxTaches] ([Id]) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- Table: Taches
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Taches]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Taches] (
        [Id]                    UNIQUEIDENTIFIER  NOT NULL,
        [ColonneId]             UNIQUEIDENTIFIER  NOT NULL,
        [CategorieId]           UNIQUEIDENTIFIER  NULL,
        [Titre]                 NVARCHAR(200)     NOT NULL,
        [Description]           NVARCHAR(MAX)     NULL,
        [Priorite]              INT               NOT NULL,
        [DateEcheance]          DATE              NULL,
        [DureeEstimeeMinutes]   INT               NULL,
        [Position]              INT               NOT NULL,
        [DateCreation]          DATETIMEOFFSET(7)  NOT NULL,
        [DateCompletion]        DATETIMEOFFSET(7)  NULL,
        CONSTRAINT [PK_Taches] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Taches_ColonnesTaches_ColonneId] FOREIGN KEY ([ColonneId])
            REFERENCES [dbo].[ColonnesTaches] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Taches_Categories_CategorieId] FOREIGN KEY ([CategorieId])
            REFERENCES [dbo].[Categories] ([Id])
    );
END
GO

-- =============================================
-- Table: TachesObjectifs (junction table)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TachesObjectifs]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[TachesObjectifs] (
        [TacheId]      UNIQUEIDENTIFIER NOT NULL,
        [ObjectifId]   UNIQUEIDENTIFIER NOT NULL,
        CONSTRAINT [PK_TachesObjectifs] PRIMARY KEY ([TacheId], [ObjectifId]),
        CONSTRAINT [FK_TachesObjectifs_Taches_TacheId] FOREIGN KEY ([TacheId])
            REFERENCES [dbo].[Taches] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_TachesObjectifs_ObjectifsPersonnels_ObjectifId] FOREIGN KEY ([ObjectifId])
            REFERENCES [dbo].[ObjectifsPersonnels] ([Id])
    );
END
GO

PRINT 'LifeBalanceDB created successfully!';
GO
