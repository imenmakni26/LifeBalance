using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormTransactions
    {
        private System.ComponentModel.IContainer components = null;
        private Panel _panelHaut;
        private ComboBox _cmbCompte;
        private ComboBox _cmbCategorie;
        private ComboBox _cmbType;
        private NumericUpDown _numMontant;
        private TextBox _txtDescription;
        private Button _btnEnregistrer;
        private DataGridView _gridTransactions;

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
            _cmbCompte = new ComboBox();
            _cmbCategorie = new ComboBox();
            _cmbType = new ComboBox();
            _numMontant = new NumericUpDown();
            _txtDescription = new TextBox();
            _btnEnregistrer = new Button();
            _gridTransactions = new DataGridView();

            _panelHaut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(_numMontant)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(_gridTransactions)).BeginInit();
            SuspendLayout();

            // _panelHaut
            _panelHaut.BackColor = Color.White;
            _panelHaut.Controls.Add(_cmbCompte);
            _panelHaut.Controls.Add(_cmbCategorie);
            _panelHaut.Controls.Add(_cmbType);
            _panelHaut.Controls.Add(_numMontant);
            _panelHaut.Controls.Add(_txtDescription);
            _panelHaut.Controls.Add(_btnEnregistrer);
            _panelHaut.Dock = DockStyle.Top;
            _panelHaut.Location = new Point(0, 0);
            _panelHaut.Name = "_panelHaut";
            _panelHaut.Padding = new Padding(14);
            _panelHaut.Size = new Size(964, 82);

            // _cmbCompte
            _cmbCompte.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCompte.Location = new Point(14, 22);
            _cmbCompte.Name = "_cmbCompte";
            _cmbCompte.Size = new Size(170, 25);

            // _cmbCategorie
            _cmbCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCategorie.Location = new Point(194, 22);
            _cmbCategorie.Name = "_cmbCategorie";
            _cmbCategorie.Size = new Size(170, 25);

            // _cmbType
            _cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbType.Items.AddRange(new object[] { "0 - Revenu", "1 - Depense" });
            _cmbType.Location = new Point(374, 22);
            _cmbType.Name = "_cmbType";
            _cmbType.SelectedIndex = 1;
            _cmbType.Size = new Size(120, 25);

            // _numMontant
            _numMontant.DecimalPlaces = 3;
            _numMontant.Location = new Point(504, 22);
            _numMontant.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            _numMontant.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            _numMontant.Name = "_numMontant";
            _numMontant.Size = new Size(110, 25);
            _numMontant.Value = new decimal(new int[] { 10000, 0, 0, 196608 });

            // _txtDescription
            _txtDescription.Location = new Point(624, 22);
            _txtDescription.Name = "_txtDescription";
            _txtDescription.Size = new Size(170, 25);

            // _btnEnregistrer
            _btnEnregistrer.BackColor = Color.FromArgb(16, 185, 129);
            _btnEnregistrer.Cursor = Cursors.Hand;
            _btnEnregistrer.FlatAppearance.BorderSize = 0;
            _btnEnregistrer.FlatStyle = FlatStyle.Flat;
            _btnEnregistrer.ForeColor = Color.White;
            _btnEnregistrer.Location = new Point(804, 21);
            _btnEnregistrer.Name = "_btnEnregistrer";
            _btnEnregistrer.Size = new Size(120, 32);
            _btnEnregistrer.Text = "Enregistrer";

            // _gridTransactions
            _gridTransactions.AllowUserToAddRows = false;
            _gridTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridTransactions.BackgroundColor = Color.White;
            _gridTransactions.BorderStyle = BorderStyle.None;
            _gridTransactions.Dock = DockStyle.Fill;
            _gridTransactions.Location = new Point(0, 82);
            _gridTransactions.Name = "_gridTransactions";
            _gridTransactions.ReadOnly = true;
            _gridTransactions.RowHeadersVisible = false;
            _gridTransactions.Size = new Size(964, 439);

            // FormTransactions
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(964, 521);
            Controls.Add(_gridTransactions);
            Controls.Add(_panelHaut);
            Font = new Font("Segoe UI", 10F);
            Name = "FormTransactions";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Transactions Financières — LifeBalance";

            _panelHaut.ResumeLayout(false);
            _panelHaut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(_numMontant)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(_gridTransactions)).EndInit();
            ResumeLayout(false);
        }
    }
}