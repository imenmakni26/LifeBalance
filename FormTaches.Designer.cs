using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormTaches
    {
        private System.ComponentModel.IContainer components = null;
        private Panel _panelHaut;
        private ComboBox _cmbTableau;
        private TextBox _txtTitre;
        private NumericUpDown _numPriorite;
        private Button _btnAjouter;
        private Button _btnModifier;
        private Button _btnSupprimer;
        private TableLayoutPanel _panelKanban;
        private Panel _colAFairePanel;
        private Label _lblColAFaire;
        private ListBox _lstAFaire;
        private Panel _colEnCoursPanel;
        private Label _lblColEnCours;
        private ListBox _lstEnCours;
        private Panel _colTermineePanel;
        private Label _lblColTerminee;
        private ListBox _lstTerminee;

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
            _panelHaut = new Panel();
            _cmbTableau = new ComboBox();
            _txtTitre = new TextBox();
            _numPriorite = new NumericUpDown();
            _btnAjouter = new Button();
            _btnModifier = new Button();
            _btnSupprimer = new Button();

            _panelKanban = new TableLayoutPanel();
            CreerColonneKanban(out _colAFairePanel, out _lblColAFaire, out _lstAFaire, "À faire", ThemeLifeBalance.AccentBleu);
            CreerColonneKanban(out _colEnCoursPanel, out _lblColEnCours, out _lstEnCours, "En cours", Color.FromArgb(217, 119, 6));
            CreerColonneKanban(out _colTermineePanel, out _lblColTerminee, out _lstTerminee, "Terminée", ThemeLifeBalance.AccentVert);

            _panelHaut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(_numPriorite)).BeginInit();
            _panelKanban.SuspendLayout();
            _colAFairePanel.SuspendLayout();
            _colEnCoursPanel.SuspendLayout();
            _colTermineePanel.SuspendLayout();
            SuspendLayout();

            // _panelHaut
            _panelHaut.BackColor = ThemeLifeBalance.FondCarte;
            _panelHaut.Controls.Add(_cmbTableau);
            _panelHaut.Controls.Add(_txtTitre);
            _panelHaut.Controls.Add(_numPriorite);
            _panelHaut.Controls.Add(_btnAjouter);
            _panelHaut.Controls.Add(_btnModifier);
            _panelHaut.Controls.Add(_btnSupprimer);
            _panelHaut.Dock = DockStyle.Top;
            _panelHaut.Height = 76;
            _panelHaut.Padding = new Padding(14);

            _cmbTableau.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbTableau.Location = new Point(14, 21);
            _cmbTableau.Size = new Size(165, 25);

            _txtTitre.Location = new Point(188, 21);
            _txtTitre.Size = new Size(220, 25);

            _numPriorite.Location = new Point(416, 21);
            _numPriorite.Maximum = 2;
            _numPriorite.Size = new Size(60, 25);
            _numPriorite.Value = 1;

            _btnAjouter.Location = new Point(488, 20);
            _btnAjouter.Size = new Size(105, 32);
            _btnAjouter.Text = "Ajouter";
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnAjouter, ThemeLifeBalance.AccentBleu);

            _btnModifier.Location = new Point(601, 20);
            _btnModifier.Size = new Size(110, 32);
            _btnModifier.Text = "Modifier";
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnModifier, Color.FromArgb(71, 85, 105));

            _btnSupprimer.Location = new Point(719, 20);
            _btnSupprimer.Size = new Size(115, 32);
            _btnSupprimer.Text = "Supprimer";
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnSupprimer, Color.FromArgb(220, 38, 38));

            // _panelKanban
            _panelKanban.ColumnCount = 3;
            _panelKanban.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            _panelKanban.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            _panelKanban.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            _panelKanban.Controls.Add(_colAFairePanel, 0, 0);
            _panelKanban.Controls.Add(_colEnCoursPanel, 1, 0);
            _panelKanban.Controls.Add(_colTermineePanel, 2, 0);
            _panelKanban.Dock = DockStyle.Fill;
            _panelKanban.Padding = new Padding(14);
            _panelKanban.RowCount = 1;
            _panelKanban.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // FormTaches
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeLifeBalance.FondPrincipal;
            ClientSize = new Size(1020, 600);
            Controls.Add(_panelKanban);
            Controls.Add(_panelHaut);
            Font = new Font("Segoe UI", 10F);
            Name = "FormTaches";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kanban Tâches (Drag & Drop) — LifeBalance";

            _panelHaut.ResumeLayout(false);
            _panelHaut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(_numPriorite)).EndInit();
            _panelKanban.ResumeLayout(false);
            _colAFairePanel.ResumeLayout(false);
            _colEnCoursPanel.ResumeLayout(false);
            _colTermineePanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void CreerColonneKanban(out Panel panel, out Label lblTitre, out ListBox listBox, string titre, Color couleurAccent)
        {
            panel = new Panel();
            lblTitre = new Label();
            listBox = new ListBox();

            panel.BackColor = ThemeLifeBalance.FondCarte;
            panel.Dock = DockStyle.Fill;
            panel.Margin = new Padding(6);
            panel.Padding = new Padding(10);

            lblTitre.Dock = DockStyle.Top;
            lblTitre.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitre.ForeColor = couleurAccent;
            lblTitre.Height = 30;
            lblTitre.Text = titre;

            listBox.AllowDrop = true;
            listBox.BorderStyle = BorderStyle.None;
            listBox.Dock = DockStyle.Fill;
            listBox.Font = new Font("Segoe UI", 10F);
            listBox.ItemHeight = 28;

            panel.Controls.Add(listBox);
            panel.Controls.Add(lblTitre);
        }
    }
}