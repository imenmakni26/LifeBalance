using System;
using System.Windows.Forms;

namespace LifeBalance
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (sender, args) =>
            {
                MessageBox.Show(
                    "Une erreur inattendue s'est produite :\n" + args.Exception.Message,
                    "LifeBalance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            };

            while (true)
            {
                Utilisateurs utilisateurConnecte = null;

                using (var formLogin = new FormLogin())
                {
                    if (formLogin.ShowDialog() == DialogResult.OK)
                    {
                        utilisateurConnecte = formLogin.UtilisateurConnecte;
                    }
                }

                if (utilisateurConnecte == null)
                {
                    break;
                }

                SessionUtilisateur.OuvrirSession(utilisateurConnecte);

                try
                {
                    Application.Run(new FormPrincipal());
                }
                finally
                {
                    SessionUtilisateur.FermerSession();
                }
            }
        }
    }
}