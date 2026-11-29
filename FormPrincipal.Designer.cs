using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private Panel _panelSidebar;
        private Panel _panelContent;
        private Label _lblLogo;
        private Label _lblTitrePage;
        private TableLayoutPanel _panelCartes;
        private Panel _carteTaches;
        private Label _lblTitreTaches;
        private Label _lblValeurTaches;
        private Panel _carteHabitudes;
        private Label _lblTitreHabitudes;
        private Label _lblValeurHabitudes;
        private Panel _carteSolde;
        private Label _lblTitreSolde;
        private Label _lblValeurSolde;
        private Panel _carteBudget;
        private Label _lblTitreBudget;
        private Label _lblValeurBudget;
        private Button _btnDashboard;
        private Button _btnTaches;
        private Button _btnHabitudes;
        private Button _btnComptes;
        private Button _btnTransactions;
        private Button _btnBudgetsEpargne;
        private Button _btnCategories;
        private Button _btnActualiser;
        private Button _btnDeconnexion;
        private DataGridView _gridApercu;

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
            Color bgPrincipal = ThemeLifeBalance.FondPrincipal;
            Color bgSidebar = ThemeLifeBalance.FondCarte;
            Color bgCarte = ThemeLifeBalance.FondCarte;
            Color textePrincipal = ThemeLifeBalance.TextePrincipal;
            Color texteSecondaire = ThemeLifeBalance.TexteSecondaire;
            Color accentBleu = ThemeLifeBalance.AccentBleu;
            Color accentVert = ThemeLifeBalance.AccentVert;

            _panelSidebar = new Panel();
            _panelContent = new Panel();
            _lblLogo = new Label();
            _lblTitrePage = new Label();
            _panelCartes = new TableLayoutPanel();

            CreerCarteDesigner(out _carteTaches, out _lblTitreTaches, out _lblValeurTaches,
                "Tâches actives", "0", accentBleu, bgCarte, texteSecondaire);
            CreerCarteDesigner(out _carteHabitudes, out _lblTitreHabitudes, out _lblValeurHabitudes,
                "Habitudes actives", "0", accentVert, bgCarte, texteSecondaire);
            CreerCarteDesigner(out _carteSolde, out _lblTitreSolde, out _lblValeurSolde,
                "Solde courant comptes", "0,000 TND", textePrincipal, bgCarte, texteSecondaire);
            CreerCarteDesigner(out _carteBudget, out _lblTitreBudget, out _lblValeurBudget,
                "Budgets actifs", "0", accentBleu, bgCarte, texteSecondaire);

            _btnDashboard = new Button();
            _btnTaches = new Button();
            _btnHabitudes = new Button();
            _btnComptes = new Button();
            _btnTransactions = new Button();
            _btnBudgetsEpargne = new Button();
            _btnCategories = new Button();
            _btnActualiser = new Button();
            _btnDeconnexion = new Button();
            _gridApercu = new DataGridView();

            _panelSidebar.SuspendLayout();
            _panelContent.SuspendLayout();
            _panelCartes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(_gridApercu)).BeginInit();
            SuspendLayout();

            // _panelSidebar
            _panelSidebar.BackColor = bgSidebar;
            _panelSidebar.Dock = DockStyle.Left;
            _panelSidebar.Location = new Point(0, 0);
            _panelSidebar.Name = "_panelSidebar";
            _panelSidebar.Padding = new Padding(14);
            _panelSidebar.Size = new Size(235, 700);
            _panelSidebar.TabIndex = 0;

            // Ordre d'ajout inversé pour DockStyle.Top
            _panelSidebar.Controls.Add(_btnDeconnexion);
            _panelSidebar.Controls.Add(_btnActualiser);
            _panelSidebar.Controls.Add(_btnCategories);
            _panelSidebar.Controls.Add(_btnBudgetsEpargne);
            _panelSidebar.Controls.Add(_btnTransactions);
            _panelSidebar.Controls.Add(_btnComptes);
            _panelSidebar.Controls.Add(_btnHabitudes);
            _panelSidebar.Controls.Add(_btnTaches);
            _panelSidebar.Controls.Add(_btnDashboard);
            _panelSidebar.Controls.Add(_lblLogo);

            // _lblLogo
            _lblLogo.Dock = DockStyle.Top;
            _lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            _lblLogo.ForeColor = accentBleu;
            _lblLogo.Location = new Point(14, 14);
            _lblLogo.Name = "_lblLogo";
            _lblLogo.Size = new Size(207, 44);
            _lblLogo.Text = "LifeBalance";

            ConfigurerBoutonMenu(_btnDashboard, "Tableau de bord", true, accentBleu, textePrincipal, bgSidebar);
            ConfigurerBoutonMenu(_btnTaches, "Tâches & Tableaux", false, accentBleu, textePrincipal, bgSidebar);
            ConfigurerBoutonMenu(_btnHabitudes, "Habitudes", false, accentBleu, textePrincipal, bgSidebar);
            ConfigurerBoutonMenu(_btnComptes, "Comptes", false, accentBleu, textePrincipal, bgSidebar);
            ConfigurerBoutonMenu(_btnTransactions, "Transactions", false, accentBleu, textePrincipal, bgSidebar);
            ConfigurerBoutonMenu(_btnBudgetsEpargne, "Budgets & Épargne", false, accentBleu, textePrincipal, bgSidebar);
            ConfigurerBoutonMenu(_btnCategories, "Catégories", false, accentBleu, textePrincipal, bgSidebar);
            ConfigurerBoutonMenu(_btnActualiser, "Actualiser", false, accentBleu, textePrincipal, bgSidebar);

            _btnDeconnexion.BackColor = Color.FromArgb(254, 242, 242);
            _btnDeconnexion.Cursor = Cursors.Hand;
            _btnDeconnexion.Dock = DockStyle.Top;
            _btnDeconnexion.FlatAppearance.BorderSize = 0;
            _btnDeconnexion.FlatStyle = FlatStyle.Flat;
            _btnDeconnexion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnDeconnexion.ForeColor = Color.FromArgb(220, 38, 38);
            _btnDeconnexion.Margin = new Padding(0, 8, 0, 0);
            _btnDeconnexion.Name = "_btnDeconnexion";
            _btnDeconnexion.Padding = new Padding(12, 0, 0, 0);
            _btnDeconnexion.Size = new Size(207, 38);
            _btnDeconnexion.Text = "Déconnexion";
            _btnDeconnexion.TextAlign = ContentAlignment.MiddleLeft;

            // _panelContent
            _panelContent.BackColor = bgPrincipal;
            _panelContent.Dock = DockStyle.Fill;
            _panelContent.Location = new Point(235, 0);
            _panelContent.Name = "_panelContent";
            _panelContent.Padding = new Padding(24);
            _panelContent.Size = new Size(945, 700);
            _panelContent.TabIndex = 1;

            _panelContent.Controls.Add(_gridApercu);
            _panelContent.Controls.Add(_panelCartes);
            _panelContent.Controls.Add(_lblTitrePage);

            // _lblTitrePage
            _lblTitrePage.Dock = DockStyle.Top;
            _lblTitrePage.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            _lblTitrePage.ForeColor = textePrincipal;
            _lblTitrePage.Location = new Point(24, 24);
            _lblTitrePage.Name = "_lblTitrePage";
            _lblTitrePage.Size = new Size(897, 42);
            _lblTitrePage.Text = "Vue d'ensemble";

            // _panelCartes
            _panelCartes.ColumnCount = 4;
            _panelCartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            _panelCartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            _panelCartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            _panelCartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            _panelCartes.Controls.Add(_carteTaches, 0, 0);
            _panelCartes.Controls.Add(_carteHabitudes, 1, 0);
            _panelCartes.Controls.Add(_carteSolde, 2, 0);
            _panelCartes.Controls.Add(_carteBudget, 3, 0);
            _panelCartes.Dock = DockStyle.Top;
            _panelCartes.Location = new Point(24, 66);
            _panelCartes.Margin = new Padding(0, 0, 0, 14);
            _panelCartes.Name = "_panelCartes";
            _panelCartes.RowCount = 1;
            _panelCartes.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _panelCartes.Size = new Size(897, 130);

            // _gridApercu
            _gridApercu.Dock = DockStyle.Fill;
            _gridApercu.Location = new Point(24, 196);
            _gridApercu.Name = "_gridApercu";
            _gridApercu.Size = new Size(897, 480);

            // FormPrincipal
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgPrincipal;
            ClientSize = new Size(1180, 700);
            Controls.Add(_panelContent);
            Controls.Add(_panelSidebar);
            Font = new Font("Segoe UI", 10F);
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LifeBalance — Productivité & Finance";

            _panelSidebar.ResumeLayout(false);
            _panelContent.ResumeLayout(false);
            _panelCartes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(_gridApercu)).EndInit();
            ResumeLayout(false);
        }

        private void ConfigurerBoutonMenu(Button btn, string texte, bool actif, Color accentBleu, Color textePrincipal, Color bgSidebar)
        {
            btn.BackColor = actif ? ThemeLifeBalance.FondSurvol : bgSidebar;
            btn.Cursor = Cursors.Hand;
            btn.Dock = DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9.5F, actif ? FontStyle.Bold : FontStyle.Regular);
            btn.ForeColor = actif ? accentBleu : textePrincipal;
            btn.Margin = new Padding(0, 0, 0, 6);
            btn.Name = "btn" + texte.Replace(" ", "").Replace("&", "");
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Size = new Size(207, 38);
            btn.Text = texte;
            btn.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void CreerCarteDesigner(out Panel carte, out Label lblTitre, out Label lblValeur,
            string titre, string valeurInitiale, Color couleurValeur, Color bgCarte, Color texteSecondaire)
        {
            carte = new Panel();
            lblTitre = new Label();
            lblValeur = new Label();

            carte.BackColor = bgCarte;
            carte.Dock = DockStyle.Fill;
            carte.Margin = new Padding(0, 0, 12, 0);
            carte.Padding = new Padding(16);

            lblTitre.Dock = DockStyle.Top;
            lblTitre.Font = new Font("Segoe UI", 9.5F);
            lblTitre.ForeColor = texteSecondaire;
            lblTitre.Size = new Size(180, 24);
            lblTitre.Text = titre;

            lblValeur.Dock = DockStyle.Fill;
            lblValeur.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblValeur.ForeColor = couleurValeur;
            lblValeur.Text = valeurInitiale;

            carte.Controls.Add(lblValeur);
            carte.Controls.Add(lblTitre);
        }
    }
}