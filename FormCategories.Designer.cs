using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormCategories
    {
        private System.ComponentModel.IContainer components = null;
        private Panel _panelHaut;
        private TextBox _txtNom;
        private ComboBox _cmbTypeCategorie;
        private Button _btnAjouter;
        private DataGridView _gridCategories;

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
            _cmbTypeCategorie = new ComboBox();
            _btnAjouter = new Button();
            _gridCategories = new DataGridView();

            _panelHaut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(_gridCategories)).BeginInit();
            SuspendLayout();

            // _panelHaut
            _panelHaut.BackColor = ThemeLifeBalance.FondCarte;
            _panelHaut.Controls.Add(_txtNom);
            _panelHaut.Controls.Add(_cmbTypeCategorie);
            _panelHaut.Controls.Add(_btnAjouter);
            _panelHaut.Dock = DockStyle.Top;
            _panelHaut.Height = 76;
            _panelHaut.Padding = new Padding(14);

            // _txtNom
            _txtNom.Location = new Point(14, 22);
            _txtNom.Name = "_txtNom";
            _txtNom.Size = new Size(250, 25);

            // _cmbTypeCategorie
            _cmbTypeCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbTypeCategorie.Items.AddRange(new object[] { "0 - Revenu", "1 - Depense", "2 - Tache" });
            _cmbTypeCategorie.Location = new Point(278, 22);
            _cmbTypeCategorie.Name = "_cmbTypeCategorie";
            _cmbTypeCategorie.SelectedIndex = 1;
            _cmbTypeCategorie.Size = new Size(160, 25);

            // _btnAjouter
            _btnAjouter.Location = new Point(452, 21);
            _btnAjouter.Name = "_btnAjouter";
            _btnAjouter.Size = new Size(150, 32);
            _btnAjouter.Text = "Ajouter catégorie";
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnAjouter, ThemeLifeBalance.AccentBleu);

            // _gridCategories
            _gridCategories.Dock = DockStyle.Fill;
            _gridCategories.Location = new Point(0, 76);
            _gridCategories.Name = "_gridCategories";
            ThemeLifeBalance.StyliserGrille(_gridCategories);

            // FormCategories
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeLifeBalance.FondPrincipal;
            ClientSize = new Size(920, 520);
            Controls.Add(_gridCategories);
            Controls.Add(_panelHaut);
            Font = new Font("Segoe UI", 10F);
            Name = "FormCategories";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Catégories — LifeBalance";

            _panelHaut.ResumeLayout(false);
            _panelHaut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(_gridCategories)).EndInit();
            ResumeLayout(false);
        }
    }
}