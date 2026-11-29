using System;

namespace LifeBalance
{
    public static class SessionUtilisateur
    {
        public static Utilisateurs UtilisateurCourant { get; private set; }

        public static Guid UtilisateurId =>
            UtilisateurCourant?.Id ?? throw new InvalidOperationException("Aucun utilisateur connecté.");

        public static string NomAffichage =>
            !string.IsNullOrWhiteSpace(UtilisateurCourant?.NomUtilisateur)
                ? UtilisateurCourant.NomUtilisateur
                : UtilisateurCourant?.Email ?? "Utilisateur";

        public static void OuvrirSession(Utilisateurs utilisateur)
        {
            UtilisateurCourant = utilisateur ?? throw new ArgumentNullException(nameof(utilisateur));
        }

        public static void FermerSession()
        {
            UtilisateurCourant = null;
        }
    }
}