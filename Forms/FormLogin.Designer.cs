using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Panel _carteConnexion;
        private Label _lblTitre;
        private Label _lblSousTitre;
        private Label _lblIdentifiant;
        private TextBox _txtIdentifiant;
        private Label _lblMotDePasse;
        private TextBox _txtMotDePasse;
        private Button _btnConnexion;
        private Button _btnAllerInscription;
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

            _carteConnexion = new Panel();
            _lblTitre = new Label();
            _lblSousTitre = new Label();
            _lblIdentifiant = new Label();
            _txtIdentifiant = new TextBox();
            _lblMotDePasse = new Label();
            _txtMotDePasse = new TextBox();
            _btnConnexion = new Button();
            _btnAllerInscription = new Button();
            _lblMessage = new Label();

            _carteConnexion.SuspendLayout();
            SuspendLayout();

            // _carteConnexion
            _carteConnexion.BackColor = bgCarte;
            _carteConnexion.Controls.Add(_lblMessage);
            _carteConnexion.Controls.Add(_btnAllerInscription);
            _carteConnexion.Controls.Add(_btnConnexion);
            _carteConnexion.Controls.Add(_txtMotDePasse);
            _carteConnexion.Controls.Add(_lblMotDePasse);
            _carteConnexion.Controls.Add(_txtIdentifiant);
            _carteConnexion.Controls.Add(_lblIdentifiant);
            _carteConnexion.Controls.Add(_lblSousTitre);
            _carteConnexion.Controls.Add(_lblTitre);
            _carteConnexion.Location = new Point(370, 95);
            _carteConnexion.Name = "_carteConnexion";
            _carteConnexion.Padding = new Padding(28);
            _carteConnexion.Size = new Size(420, 440);

            // _lblTitre
            _lblTitre.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _lblTitre.ForeColor = accentBleu;
            _lblTitre.Location = new Point(28, 24);
            _lblTitre.Name = "_lblTitre";
            _lblTitre.Size = new Size(360, 36);
            _lblTitre.Text = "LifeBalance";

            // _lblSousTitre
            _lblSousTitre.Font = new Font("Segoe UI", 10F);
            _lblSousTitre.ForeColor = texteSecondaire;
            _lblSousTitre.Location = new Point(28, 62);
            _lblSousTitre.Name = "_lblSousTitre";
            _lblSousTitre.Size = new Size(360, 24);
            _lblSousTitre.Text = "Connectez-vous à votre espace personnel";

            // _lblIdentifiant
            _lblIdentifiant.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblIdentifiant.ForeColor = textePrincipal;
            _lblIdentifiant.Location = new Point(28, 102);
            _lblIdentifiant.Name = "_lblIdentifiant";
            _lblIdentifiant.Size = new Size(360, 22);
            _lblIdentifiant.Text = "Nom d'utilisateur ou Email";

            // _txtIdentifiant
            _txtIdentifiant.Font = new Font("Segoe UI", 10.5F);
            _txtIdentifiant.Location = new Point(28, 128);
            _txtIdentifiant.Name = "_txtIdentifiant";
            _txtIdentifiant.Size = new Size(360, 28);

            // _lblMotDePasse
            _lblMotDePasse.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblMotDePasse.ForeColor = textePrincipal;
            _lblMotDePasse.Location = new Point(28, 170);
            _lblMotDePasse.Name = "_lblMotDePasse";
            _lblMotDePasse.Size = new Size(360, 22);
            _lblMotDePasse.Text = "Mot de passe";

            // _txtMotDePasse
            _txtMotDePasse.Font = new Font("Segoe UI", 10.5F);
            _txtMotDePasse.Location = new Point(28, 196);
            _txtMotDePasse.Name = "_txtMotDePasse";
            _txtMotDePasse.PasswordChar = '●';
            _txtMotDePasse.Size = new Size(360, 28);

            // _btnConnexion
            _btnConnexion.BackColor = accentBleu;
            _btnConnexion.Cursor = Cursors.Hand;
            _btnConnexion.FlatAppearance.BorderSize = 0;
            _btnConnexion.FlatStyle = FlatStyle.Flat;
            _btnConnexion.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _btnConnexion.ForeColor = Color.White;
            _btnConnexion.Location = new Point(28, 248);
            _btnConnexion.Name = "_btnConnexion";
            _btnConnexion.Size = new Size(360, 40);
            _btnConnexion.Text = "Se connecter";

            // _btnAllerInscription
            _btnAllerInscription.BackColor = Color.FromArgb(239, 246, 255);
            _btnAllerInscription.Cursor = Cursors.Hand;
            _btnAllerInscription.FlatAppearance.BorderSize = 0;
            _btnAllerInscription.FlatStyle = FlatStyle.Flat;
            _btnAllerInscription.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnAllerInscription.ForeColor = accentBleu;
            _btnAllerInscription.Location = new Point(28, 298);
            _btnAllerInscription.Name = "_btnAllerInscription";
            _btnAllerInscription.Size = new Size(360, 38);
            _btnAllerInscription.Text = "Créer un compte";

            // _lblMessage
            _lblMessage.Font = new Font("Segoe UI", 9F);
            _lblMessage.ForeColor = Color.FromArgb(220, 38, 38);
            _lblMessage.Location = new Point(28, 348);
            _lblMessage.Name = "_lblMessage";
            _lblMessage.Size = new Size(360, 56);
            _lblMessage.Text = "";

            // FormLogin
            AcceptButton = _btnConnexion;
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgPrincipal;
            ClientSize = new Size(1164, 681);
            Controls.Add(_carteConnexion);
            Font = new Font("Segoe UI", 10F);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Connexion — LifeBalance";

            _carteConnexion.ResumeLayout(false);
            _carteConnexion.PerformLayout();
            ResumeLayout(false);
        }
    }
}