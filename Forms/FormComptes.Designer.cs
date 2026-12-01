using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormComptes
    {
        private System.ComponentModel.IContainer components = null;
        private Panel _panelHaut;
        private TextBox _txtNom;
        private ComboBox _cmbTypeCompte;
        private NumericUpDown _numSoldeInitial;
        private TextBox _txtDevise;
        private Button _btnAjouter;
        private DataGridView _gridComptes;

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
            _cmbTypeCompte = new ComboBox();
            _numSoldeInitial = new NumericUpDown();
            _txtDevise = new TextBox();
            _btnAjouter = new Button();
            _gridComptes = new DataGridView();

            _panelHaut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(_numSoldeInitial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(_gridComptes)).BeginInit();
            SuspendLayout();

            // _panelHaut
            _panelHaut.BackColor = Color.White;
            _panelHaut.Controls.Add(_txtNom);
            _panelHaut.Controls.Add(_cmbTypeCompte);
            _panelHaut.Controls.Add(_numSoldeInitial);
            _panelHaut.Controls.Add(_txtDevise);
            _panelHaut.Controls.Add(_btnAjouter);
            _panelHaut.Dock = DockStyle.Top;
            _panelHaut.Location = new Point(0, 0);
            _panelHaut.Name = "_panelHaut";
            _panelHaut.Padding = new Padding(14);
            _panelHaut.Size = new Size(964, 82);

            // _txtNom
            _txtNom.Location = new Point(14, 22);
            _txtNom.Name = "_txtNom";
            _txtNom.Size = new Size(210, 25);

            // _cmbTypeCompte
            _cmbTypeCompte.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbTypeCompte.Items.AddRange(new object[] { "0 - Courant", "1 - Especes", "2 - Epargne" });
            _cmbTypeCompte.Location = new Point(234, 22);
            _cmbTypeCompte.Name = "_cmbTypeCompte";
            _cmbTypeCompte.SelectedIndex = 0;
            _cmbTypeCompte.Size = new Size(150, 25);

            // _numSoldeInitial
            _numSoldeInitial.DecimalPlaces = 3;
            _numSoldeInitial.Location = new Point(394, 22);
            _numSoldeInitial.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            _numSoldeInitial.Minimum = new decimal(new int[] { 999999999, 0, 0, -2147483648 });
            _numSoldeInitial.Name = "_numSoldeInitial";
            _numSoldeInitial.Size = new Size(140, 25);
            _numSoldeInitial.Value = new decimal(new int[] { 0, 0, 0, 196608 });

            // _txtDevise
            _txtDevise.Location = new Point(544, 22);
            _txtDevise.MaxLength = 3;
            _txtDevise.Name = "_txtDevise";
            _txtDevise.Size = new Size(70, 25);
            _txtDevise.Text = "TND";

            // _btnAjouter
            _btnAjouter.BackColor = Color.FromArgb(37, 99, 235);
            _btnAjouter.Cursor = Cursors.Hand;
            _btnAjouter.FlatAppearance.BorderSize = 0;
            _btnAjouter.FlatStyle = FlatStyle.Flat;
            _btnAjouter.ForeColor = Color.White;
            _btnAjouter.Location = new Point(628, 21);
            _btnAjouter.Name = "_btnAjouter";
            _btnAjouter.Size = new Size(140, 32);
            _btnAjouter.Text = "Créer compte";

            // _gridComptes
            _gridComptes.AllowUserToAddRows = false;
            _gridComptes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridComptes.BackgroundColor = Color.White;
            _gridComptes.BorderStyle = BorderStyle.None;
            _gridComptes.Dock = DockStyle.Fill;
            _gridComptes.Location = new Point(0, 82);
            _gridComptes.Name = "_gridComptes";
            _gridComptes.ReadOnly = true;
            _gridComptes.RowHeadersVisible = false;
            _gridComptes.Size = new Size(964, 439);

            // FormComptes
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(964, 521);
            Controls.Add(_gridComptes);
            Controls.Add(_panelHaut);
            Font = new Font("Segoe UI", 10F);
            Name = "FormComptes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Comptes Financiers — LifeBalance";

            _panelHaut.ResumeLayout(false);
            _panelHaut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(_numSoldeInitial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(_gridComptes)).EndInit();
            ResumeLayout(false);
        }
    }
}