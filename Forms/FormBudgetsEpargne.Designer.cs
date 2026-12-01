using System.Drawing;
using System.Windows.Forms;

namespace LifeBalance
{
    partial class FormBudgetsEpargne
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl _tabControl;
        private TabPage _tabBudgets;
        private TabPage _tabEpargne;
        private Panel _panelBudgetHaut;
        private ComboBox _cmbCategorieBudget;
        private NumericUpDown _numLimiteBudget;
        private Button _btnAjouterBudget;
        private DataGridView _gridBudgets;
        private Panel _panelEpargneHaut;
        private TextBox _txtNomEpargne;
        private NumericUpDown _numCibleEpargne;
        private Button _btnAjouterEpargne;
        private DataGridView _gridEpargne;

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
            _tabControl = new TabControl();
            _tabBudgets = new TabPage();
            _tabEpargne = new TabPage();
            _panelBudgetHaut = new Panel();
            _cmbCategorieBudget = new ComboBox();
            _numLimiteBudget = new NumericUpDown();
            _btnAjouterBudget = new Button();
            _gridBudgets = new DataGridView();
            _panelEpargneHaut = new Panel();
            _txtNomEpargne = new TextBox();
            _numCibleEpargne = new NumericUpDown();
            _btnAjouterEpargne = new Button();
            _gridEpargne = new DataGridView();

            _tabControl.SuspendLayout();
            _tabBudgets.SuspendLayout();
            _tabEpargne.SuspendLayout();
            _panelBudgetHaut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(_numLimiteBudget)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(_gridBudgets)).BeginInit();
            _panelEpargneHaut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(_numCibleEpargne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(_gridEpargne)).BeginInit();
            SuspendLayout();

            // _tabControl
            _tabControl.Dock = DockStyle.Fill;
            _tabControl.Controls.Add(_tabBudgets);
            _tabControl.Controls.Add(_tabEpargne);
            _tabControl.Location = new Point(0, 0);
            _tabControl.Name = "_tabControl";
            _tabControl.Size = new Size(964, 521);

            // _tabBudgets
            _tabBudgets.BackColor = Color.FromArgb(248, 250, 252);
            _tabBudgets.Controls.Add(_gridBudgets);
            _tabBudgets.Controls.Add(_panelBudgetHaut);
            _tabBudgets.Padding = new Padding(12);
            _tabBudgets.Text = "Budgets";

            // _panelBudgetHaut
            _panelBudgetHaut.BackColor = Color.White;
            _panelBudgetHaut.Controls.Add(_cmbCategorieBudget);
            _panelBudgetHaut.Controls.Add(_numLimiteBudget);
            _panelBudgetHaut.Controls.Add(_btnAjouterBudget);
            _panelBudgetHaut.Dock = DockStyle.Top;
            _panelBudgetHaut.Height = 76;
            _panelBudgetHaut.Padding = new Padding(12);

            _cmbCategorieBudget.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCategorieBudget.Location = new Point(14, 20);
            _cmbCategorieBudget.Size = new Size(220, 25);

            _numLimiteBudget.DecimalPlaces = 3;
            _numLimiteBudget.Location = new Point(248, 20);
            _numLimiteBudget.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            _numLimiteBudget.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            _numLimiteBudget.Size = new Size(140, 25);
            _numLimiteBudget.Value = new decimal(new int[] { 500000, 0, 0, 196608 });

            _btnAjouterBudget.BackColor = Color.FromArgb(37, 99, 235);
            _btnAjouterBudget.Cursor = Cursors.Hand;
            _btnAjouterBudget.FlatAppearance.BorderSize = 0;
            _btnAjouterBudget.FlatStyle = FlatStyle.Flat;
            _btnAjouterBudget.ForeColor = Color.White;
            _btnAjouterBudget.Location = new Point(402, 19);
            _btnAjouterBudget.Size = new Size(140, 32);
            _btnAjouterBudget.Text = "Ajouter budget";

            // _gridBudgets
            _gridBudgets.AllowUserToAddRows = false;
            _gridBudgets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridBudgets.BackgroundColor = Color.White;
            _gridBudgets.BorderStyle = BorderStyle.None;
            _gridBudgets.Dock = DockStyle.Fill;
            _gridBudgets.ReadOnly = true;
            _gridBudgets.RowHeadersVisible = false;

            // _tabEpargne
            _tabEpargne.BackColor = Color.FromArgb(248, 250, 252);
            _tabEpargne.Controls.Add(_gridEpargne);
            _tabEpargne.Controls.Add(_panelEpargneHaut);
            _tabEpargne.Padding = new Padding(12);
            _tabEpargne.Text = "Objectifs d'épargne";

            // _panelEpargneHaut
            _panelEpargneHaut.BackColor = Color.White;
            _panelEpargneHaut.Controls.Add(_txtNomEpargne);
            _panelEpargneHaut.Controls.Add(_numCibleEpargne);
            _panelEpargneHaut.Controls.Add(_btnAjouterEpargne);
            _panelEpargneHaut.Dock = DockStyle.Top;
            _panelEpargneHaut.Height = 76;
            _panelEpargneHaut.Padding = new Padding(12);

            _txtNomEpargne.Location = new Point(14, 20);
            _txtNomEpargne.Size = new Size(240, 25);

            _numCibleEpargne.DecimalPlaces = 3;
            _numCibleEpargne.Location = new Point(268, 20);
            _numCibleEpargne.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            _numCibleEpargne.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            _numCibleEpargne.Size = new Size(140, 25);
            _numCibleEpargne.Value = new decimal(new int[] { 1000000, 0, 0, 196608 });

            _btnAjouterEpargne.BackColor = Color.FromArgb(16, 185, 129);
            _btnAjouterEpargne.Cursor = Cursors.Hand;
            _btnAjouterEpargne.FlatAppearance.BorderSize = 0;
            _btnAjouterEpargne.FlatStyle = FlatStyle.Flat;
            _btnAjouterEpargne.ForeColor = Color.White;
            _btnAjouterEpargne.Location = new Point(422, 19);
            _btnAjouterEpargne.Size = new Size(155, 32);
            _btnAjouterEpargne.Text = "Ajouter objectif";

            // _gridEpargne
            _gridEpargne.AllowUserToAddRows = false;
            _gridEpargne.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridEpargne.BackgroundColor = Color.White;
            _gridEpargne.BorderStyle = BorderStyle.None;
            _gridEpargne.Dock = DockStyle.Fill;
            _gridEpargne.ReadOnly = true;
            _gridEpargne.RowHeadersVisible = false;

            // FormBudgetsEpargne
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 521);
            Controls.Add(_tabControl);
            Font = new Font("Segoe UI", 10F);
            Name = "FormBudgetsEpargne";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Budgets & Épargne — LifeBalance";

            _tabControl.ResumeLayout(false);
            _tabBudgets.ResumeLayout(false);
            _tabEpargne.ResumeLayout(false);
            _panelBudgetHaut.ResumeLayout(false);
            _panelBudgetHaut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(_numLimiteBudget)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(_gridBudgets)).EndInit();
            _panelEpargneHaut.ResumeLayout(false);
            _panelEpargneHaut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(_numCibleEpargne)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(_gridEpargne)).EndInit();
            ResumeLayout(false);
        }
    }
}