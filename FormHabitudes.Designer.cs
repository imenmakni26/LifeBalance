using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormHabitudes
    {
        private System.ComponentModel.IContainer components = null;
        private Panel _panelHaut;
        private TextBox _txtNom;
        private ComboBox _cmbFrequence;
        private Button _btnAjouter;
        private Button _btnValiderJour;
        private DataGridView _gridHabitudes;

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
            _txtNom = new TextBox();
            _cmbFrequence = new ComboBox();
            _btnAjouter = new Button();
            _btnValiderJour = new Button();
            _gridHabitudes = new DataGridView();

            _panelHaut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(_gridHabitudes)).BeginInit();
            SuspendLayout();

            // _panelHaut
            _panelHaut.BackColor = ThemeLifeBalance.FondCarte;
            _panelHaut.Controls.Add(_txtNom);
            _panelHaut.Controls.Add(_cmbFrequence);
            _panelHaut.Controls.Add(_btnAjouter);
            _panelHaut.Controls.Add(_btnValiderJour);
            _panelHaut.Dock = DockStyle.Top;
            _panelHaut.Height = 82;
            _panelHaut.Padding = new Padding(14);

            // _txtNom
            _txtNom.Location = new Point(14, 22);
            _txtNom.Name = "_txtNom";
            _txtNom.Size = new Size(260, 25);

            // _cmbFrequence
            _cmbFrequence.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFrequence.Items.AddRange(new object[] { "0 - Quotidienne", "1 - Hebdomadaire", "2 - Mensuelle" });
            _cmbFrequence.Location = new Point(286, 22);
            _cmbFrequence.Name = "_cmbFrequence";
            _cmbFrequence.SelectedIndex = 0;
            _cmbFrequence.Size = new Size(170, 25);

            // _btnAjouter
            _btnAjouter.Location = new Point(470, 21);
            _btnAjouter.Name = "_btnAjouter";
            _btnAjouter.Size = new Size(145, 32);
            _btnAjouter.Text = "Ajouter habitude";
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnAjouter, ThemeLifeBalance.AccentBleu);

            // _btnValiderJour
            _btnValiderJour.Location = new Point(626, 21);
            _btnValiderJour.Name = "_btnValiderJour";
            _btnValiderJour.Size = new Size(175, 32);
            _btnValiderJour.Text = "Valider aujourd'hui";
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnValiderJour, ThemeLifeBalance.AccentVert);

            // _gridHabitudes
            _gridHabitudes.Dock = DockStyle.Fill;
            _gridHabitudes.Location = new Point(0, 82);
            _gridHabitudes.Name = "_gridHabitudes";
            ThemeLifeBalance.StyliserGrille(_gridHabitudes);

            // FormHabitudes
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeLifeBalance.FondPrincipal;
            ClientSize = new Size(945, 540);
            Controls.Add(_gridHabitudes);
            Controls.Add(_panelHaut);
            Font = new Font("Segoe UI", 10F);
            Name = "FormHabitudes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Suivi des Habitudes — LifeBalance";

            _panelHaut.ResumeLayout(false);
            _panelHaut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(_gridHabitudes)).EndInit();
            ResumeLayout(false);
        }
    }
}