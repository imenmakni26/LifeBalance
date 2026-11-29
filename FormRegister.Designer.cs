using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormRegister
    {
        private System.ComponentModel.IContainer components = null;
        private Panel _carteInscription;
        private Label _lblTitre;
        private Label _lblSousTitre;
        private Label _lblNomUtilisateur;
        private TextBox _txtNomUtilisateur;
        private Label _lblEmail;
        private TextBox _txtEmail;
        private Label _lblMotDePasse;
        private TextBox _txtMotDePasse;
        private Label _lblConfirmation;
        private TextBox _txtConfirmation;
        private Button _btnCreerCompte;
        private Button _btnRetourConnexion;
        private Label _lblMessage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Color bgPrincipal = Color.FromArgb(248, 250, 252);
            Color bgCarte = Color.FromArgb(255, 255, 255);
            Color textePrincipal = Color.FromArgb(15, 23, 42);
            Color texteSecondaire = Color.FromArgb(100, 116, 139);
            Color accentBleu = Color.FromArgb(37, 99, 235);
            Color accentVert = Color.FromArgb(16, 185, 129);

            _carteInscription = new Panel();
            _lblTitre = new Label();
            _lblSousTitre = new Label();
            _lblNomUtilisateur = new Label();
            _txtNomUtilisateur = new TextBox();
            _lblEmail = new Label();
            _txtEmail = new TextBox();
            _lblMotDePasse = new Label();
            _txtMotDePasse = new TextBox();
            _lblConfirmation = new Label();
            _txtConfirmation = new TextBox();
            _btnCreerCompte = new Button();
            _btnRetourConnexion = new Button();
            _lblMessage = new Label();

            _carteInscription.SuspendLayout();
            SuspendLayout();

            // _carteInscription
            _carteInscription.BackColor = bgCarte;
            _carteInscription.Controls.Add(_lblMessage);
            _carteInscription.Controls.Add(_btnRetourConnexion);
            _carteInscription.Controls.Add(_btnCreerCompte);
            _carteInscription.Controls.Add(_txtConfirmation);
            _carteInscription.Controls.Add(_lblConfirmation);
            _carteInscription.Controls.Add(_txtMotDePasse);
            _carteInscription.Controls.Add(_lblMotDePasse);
            _carteInscription.Controls.Add(_txtEmail);
            _carteInscription.Controls.Add(_lblEmail);
            _carteInscription.Controls.Add(_txtNomUtilisateur);
            _carteInscription.Controls.Add(_lblNomUtilisateur);
            _carteInscription.Controls.Add(_lblSousTitre);
            _carteInscription.Controls.Add(_lblTitre);
            _carteInscription.Location = new Point(370, 65);
            _carteInscription.Name = "_carteInscription";
            _carteInscription.Padding = new Padding(28);
            _carteInscription.Size = new Size(420, 530);

            // _lblTitre
            _lblTitre.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            _lblTitre.ForeColor = accentBleu;
            _lblTitre.Location = new Point(28, 20);
            _lblTitre.Name = "_lblTitre";
            _lblTitre.Size = new Size(360, 34);
            _lblTitre.Text = "Créer un compte";

            // _lblSousTitre
            _lblSousTitre.Font = new Font("Segoe UI", 9.5F);
            _lblSousTitre.ForeColor = texteSecondaire;
            _lblSousTitre.Location = new Point(28, 54);
            _lblSousTitre.Name = "_lblSousTitre";
            _lblSousTitre.Size = new Size(360, 22);
            _lblSousTitre.Text = "Rejoignez LifeBalance pour gérer tâches et finances";

            // _lblNomUtilisateur
            _lblNomUtilisateur.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblNomUtilisateur.ForeColor = textePrincipal;
            _lblNomUtilisateur.Location = new Point(28, 88);
            _lblNomUtilisateur.Name = "_lblNomUtilisateur";
            _lblNomUtilisateur.Size = new Size(360, 20);
            _lblNomUtilisateur.Text = "Nom d'utilisateur";

            // _txtNomUtilisateur
            _txtNomUtilisateur.Font = new Font("Segoe UI", 10F);
            _txtNomUtilisateur.Location = new Point(28, 110);
            _txtNomUtilisateur.Name = "_txtNomUtilisateur";
            _txtNomUtilisateur.Size = new Size(360, 27);

            // _lblEmail
            _lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblEmail.ForeColor = textePrincipal;
            _lblEmail.Location = new Point(28, 148);
            _lblEmail.Name = "_lblEmail";
            _lblEmail.Size = new Size(360, 20);
            _lblEmail.Text = "Adresse e-mail";

            // _txtEmail
            _txtEmail.Font = new Font("Segoe UI", 10F);
            _txtEmail.Location = new Point(28, 170);
            _txtEmail.Name = "_txtEmail";
            _txtEmail.Size = new Size(360, 27);

            // _lblMotDePasse
            _lblMotDePasse.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblMotDePasse.ForeColor = textePrincipal;
            _lblMotDePasse.Location = new Point(28, 208);
            _lblMotDePasse.Name = "_lblMotDePasse";
            _lblMotDePasse.Size = new Size(360, 20);
            _lblMotDePasse.Text = "Mot de passe";

            // _txtMotDePasse
            _txtMotDePasse.Font = new Font("Segoe UI", 10F);
            _txtMotDePasse.Location = new Point(28, 230);
            _txtMotDePasse.Name = "_txtMotDePasse";
            _txtMotDePasse.PasswordChar = '●';
            _txtMotDePasse.Size = new Size(360, 27);

            // _lblConfirmation
            _lblConfirmation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblConfirmation.ForeColor = textePrincipal;
            _lblConfirmation.Location = new Point(28, 268);
            _lblConfirmation.Name = "_lblConfirmation";
            _lblConfirmation.Size = new Size(360, 20);
            _lblConfirmation.Text = "Confirmer le mot de passe";

            // _txtConfirmation
            _txtConfirmation.Font = new Font("Segoe UI", 10F);
            _txtConfirmation.Location = new Point(28, 290);
            _txtConfirmation.Name = "_txtConfirmation";
            _txtConfirmation.PasswordChar = '●';
            _txtConfirmation.Size = new Size(360, 27);

            // _btnCreerCompte
            _btnCreerCompte.BackColor = accentVert;
            _btnCreerCompte.Cursor = Cursors.Hand;
            _btnCreerCompte.FlatAppearance.BorderSize = 0;
            _btnCreerCompte.FlatStyle = FlatStyle.Flat;
            _btnCreerCompte.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _btnCreerCompte.ForeColor = Color.White;
            _btnCreerCompte.Location = new Point(28, 336);
            _btnCreerCompte.Name = "_btnCreerCompte";
            _btnCreerCompte.Size = new Size(360, 38);
            _btnCreerCompte.Text = "S'inscrire";

            // _btnRetourConnexion
            _btnRetourConnexion.BackColor = Color.FromArgb(239, 246, 255);
            _btnRetourConnexion.Cursor = Cursors.Hand;
            _btnRetourConnexion.FlatAppearance.BorderSize = 0;
            _btnRetourConnexion.FlatStyle = FlatStyle.Flat;
            _btnRetourConnexion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnRetourConnexion.ForeColor = accentBleu;
            _btnRetourConnexion.Location = new Point(28, 384);
            _btnRetourConnexion.Name = "_btnRetourConnexion";
            _btnRetourConnexion.Size = new Size(360, 36);
            _btnRetourConnexion.Text = "J'ai déjà un compte";

            // _lblMessage
            _lblMessage.Font = new Font("Segoe UI", 9F);
            _lblMessage.ForeColor = Color.FromArgb(220, 38, 38);
            _lblMessage.Location = new Point(28, 430);
            _lblMessage.Name = "_lblMessage";
            _lblMessage.Size = new Size(360, 68);
            _lblMessage.Text = "";

            // FormRegister
            AcceptButton = _btnCreerCompte;
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgPrincipal;
            ClientSize = new Size(1164, 681);
            Controls.Add(_carteInscription);
            Font = new Font("Segoe UI", 10F);
            Name = "FormRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inscription — LifeBalance";

            _carteInscription.ResumeLayout(false);
            _carteInscription.PerformLayout();
            ResumeLayout(false);
        }
    }
}