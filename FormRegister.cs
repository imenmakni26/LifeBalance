using System;
using System.Linq;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormRegister : Form
    {
        public Utilisateurs UtilisateurCree { get; private set; }

        public FormRegister()
        {
            InitializeComponent();
            _btnCreerCompte.Click += BtnCreerCompte_Click;
            _btnRetourConnexion.Click += (s, e) => Close();
        }

        private void BtnCreerCompte_Click(object sender, EventArgs e)
        {
            _lblMessage.Text = string.Empty;

            string nomUtilisateur = _txtNomUtilisateur.Text.Trim();
            string email = _txtEmail.Text.Trim();
            string motDePasse = _txtMotDePasse.Text;
            string confirmation = _txtConfirmation.Text;

            if (string.IsNullOrWhiteSpace(nomUtilisateur) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(motDePasse))
            {
                _lblMessage.Text = "Veuillez remplir tous les champs obligatoires.";
                return;
            }

            if (motDePasse.Length < 6)
            {
                _lblMessage.Text = "Le mot de passe doit contenir au moins 6 caractères.";
                return;
            }

            if (motDePasse != confirmation)
            {
                _lblMessage.Text = "La confirmation du mot de passe ne correspond pas.";
                return;
            }

            string nomNormalise = nomUtilisateur.ToUpperInvariant();
            string emailNormalise = email.ToUpperInvariant();

            try
            {
                using (var db = new LifeBalanceDBEntities())
                {
                    bool existeDeja = db.Utilisateurs.Any(u =>
                        u.NomUtilisateurNormalise == nomNormalise ||
                        u.EmailNormalise == emailNormalise);

                    if (existeDeja)
                    {
                        _lblMessage.Text = "Ce nom d'utilisateur ou cette adresse e-mail est déjà utilisé.";
                        return;
                    }

                    string sel = Guid.NewGuid().ToString("N");
                    var nouvelUtilisateur = new Utilisateurs
                    {
                        Id = Guid.NewGuid(),
                        NomUtilisateur = nomUtilisateur,
                        NomUtilisateurNormalise = nomNormalise,
                        Email = email,
                        EmailNormalise = emailNormalise,
                        EmailConfirme = false,
                        JetonsSecurite = sel,
                        JetonsConcurrence = Guid.NewGuid().ToString(),
                        HashMotDePasse = FormLogin.HasherMotDePasse(motDePasse, sel),
                        TelephoneConfirme = false,
                        AuthentificationDeuxFacteurs = false,
                        VerrouillageActif = false,
                        NombreEchecsAcces = 0
                    };

                    db.Utilisateurs.Add(nouvelUtilisateur);
                    db.SaveChanges();

                    UtilisateurCree = nouvelUtilisateur;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                _lblMessage.Text = "Erreur lors de l'inscription : " + ex.Message;
            }
        }
    }
}