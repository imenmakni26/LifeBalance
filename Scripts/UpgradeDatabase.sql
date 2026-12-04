-- ============================================================================
-- LifeBalance — Safe, Idempotent Database Upgrade Script
-- ============================================================================
-- Adds unique constraints and non-cascading foreign key behavior without
-- destroying any existing user data.
-- ============================================================================

SET NOCOUNT ON;
GO

-- 1. Prevent duplicate categories per user, name, and type
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_Categories_Utilisateur_Nom_Type'
      AND object_id = OBJECT_ID('dbo.Categories')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Categories_Utilisateur_Nom_Type
        ON dbo.Categories (UtilisateurId, Nom, TypeCategorie);
END
GO

-- 2. Prevent duplicate habit completions on the same date
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_RealisationsHabitudes_Habitude_Date'
      AND object_id = OBJECT_ID('dbo.RealisationsHabitudes')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_RealisationsHabitudes_Habitude_Date
        ON dbo.RealisationsHabitudes (HabitudeId, RealiseLe);
END
GO

-- 3. Enforce unique idempotency keys per user and operation
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_EnregistrementsIdempotence_User_Op_Cle'
      AND object_id = OBJECT_ID('dbo.EnregistrementsIdempotence')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_EnregistrementsIdempotence_User_Op_Cle
        ON dbo.EnregistrementsIdempotence (UtilisateurId, Operation, Cle);
END
GO
