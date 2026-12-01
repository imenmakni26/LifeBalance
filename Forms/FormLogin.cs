using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormLogin : Form
    {
        public Utilisateurs UtilisateurConnecte { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
            _btnConnexion.Click += BtnConnexion_Click;
            _btnAllerInscription.Click += BtnAllerInscription_Click;
        }

        private void BtnConnexion_Click(object sender, EventArgs e)
        {
            _lblMessage.Text = string.Empty;

            string identifiant = _txtIdentifiant.Text.Trim();
            string motDePasse = _txtMotDePasse.Text;

            if (string.IsNullOrWhiteSpace(identifiant) || string.IsNullOrEmpty(motDePasse))
            {
                _lblMessage.Text = "Veuillez saisir votre identifiant et votre mot de passe.";
                return;
            }

            string identifiantNormalise = identifiant.ToUpperInvariant();

            try
            {
                using (var db = new LifeBalanceDBEntities())
                {
                    var utilisateur = db.Utilisateurs.FirstOrDefault(u =>
                        u.NomUtilisateurNormalise == identifiantNormalise ||
                        u.EmailNormalise == identifiantNormalise);

                    if (utilisateur == null)
                    {
                        _lblMessage.Text = "Identifiant ou mot de passe incorrect.";
                        return;
                    }

                    if (utilisateur.VerrouillageActif &&
                        (!utilisateur.FinVerrouillage.HasValue || utilisateur.FinVerrouillage.Value > DateTimeOffset.Now))
                    {
                        _lblMessage.Text = "Ce compte est temporairement verrouillé.";
                        return;
                    }

                    if (!VerifierMotDePasse(motDePasse, utilisateur.HashMotDePasse, utilisateur.JetonsSecurite))
                    {
                        utilisateur.NombreEchecsAcces += 1;
                        if (utilisateur.NombreEchecsAcces >= 5)
                        {
                            utilisateur.VerrouillageActif = true;
                            utilisateur.FinVerrouillage = DateTimeOffset.Now.AddMinutes(15);
                        }
                        db.SaveChanges();

                        _lblMessage.Text = "Identifiant ou mot de passe incorrect.";
                        return;
                    }

                    utilisateur.NombreEchecsAcces = 0;
                    utilisateur.VerrouillageActif = false;
                    utilisateur.FinVerrouillage = null;
                    db.SaveChanges();

                    UtilisateurConnecte = utilisateur;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                _lblMessage.Text = "Erreur de connexion : " + ex.Message;
            }
        }

        private void BtnAllerInscription_Click(object sender, EventArgs e)
        {
            using (var formRegister = new FormRegister())
            {
                if (formRegister.ShowDialog(this) == DialogResult.OK && formRegister.UtilisateurCree != null)
                {
                    _txtIdentifiant.Text = formRegister.UtilisateurCree.NomUtilisateur;
                    _txtMotDePasse.Clear();
                    _lblMessage.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
                    _lblMessage.Text = "Compte créé avec succès. Vous pouvez maintenant vous connecter.";
                    _lblMessage.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
                }
            }
        }

        public static string HasherMotDePasse(string motDePasse, string sel)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes($"{sel}:{motDePasse}"));
                return Convert.ToBase64String(bytes);
            }
        }

        public static bool VerifierMotDePasse(string motDePasse, string hashStocke, string sel)
        {
            if (string.IsNullOrEmpty(hashStocke) || string.IsNullOrEmpty(sel))
                return false;

            string hashCalcule = HasherMotDePasse(motDePasse, sel);
            return string.Equals(hashCalcule, hashStocke, StringComparison.Ordinal);
        }
    }
}