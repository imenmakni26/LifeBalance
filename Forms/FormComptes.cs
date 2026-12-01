using System;
using System.Linq;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormComptes : Form
    {
        public FormComptes()
        {
            InitializeComponent();
            ThemeLifeBalance.StyliserGrille(_gridComptes);
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnAjouter, ThemeLifeBalance.AccentBleu);
            _btnAjouter.Click += BtnAjouter_Click;
            ChargerComptes();
        }

        private void ChargerComptes()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                var comptes = db.ComptesFinanciers
                    .Where(c => c.UtilisateurId == uid)
                    .OrderBy(c => c.Nom)
                    .ToList();

                _gridComptes.DataSource = comptes.Select(c =>
                {
                    decimal revenus = c.TransactionsFinancieres
                        .Where(tr => tr.Type == 0)
                        .Select(tr => (decimal?)tr.Montant)
                        .Sum() ?? 0m;

                    decimal depenses = c.TransactionsFinancieres
                        .Where(tr => tr.Type == 1)
                        .Select(tr => (decimal?)tr.Montant)
                        .Sum() ?? 0m;

                    return new
                    {
                        c.Id,
                        c.Nom,
                        Type = c.TypeCompte == 0 ? "Courant" : (c.TypeCompte == 1 ? "Especes" : "Epargne"),
                        c.SoldeInitial,
                        SoldeActuel = c.SoldeInitial + revenus - depenses,
                        c.Devise,
                        c.EstArchive
                    };
                }).ToList();
            }

            if (_gridComptes.Columns["Id"] != null)
            {
                _gridComptes.Columns["Id"].Visible = false;
            }
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtNom.Text))
                return;

            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                db.ComptesFinanciers.Add(new ComptesFinanciers
                {
                    Id = Guid.NewGuid(),
                    UtilisateurId = uid,
                    Nom = _txtNom.Text.Trim(),
                    TypeCompte = _cmbTypeCompte.SelectedIndex,
                    SoldeInitial = _numSoldeInitial.Value,
                    Devise = string.IsNullOrWhiteSpace(_txtDevise.Text) ? "TND" : _txtDevise.Text.Trim().ToUpper(),
                    EstArchive = false
                });

                db.SaveChanges();
            }

            _txtNom.Clear();
            _numSoldeInitial.Value = 0m;
            ChargerComptes();
        }

        private void BtnArchiver_Click(object sender, EventArgs e)
        {
            if (_gridComptes.CurrentRow == null) return;
            Guid compteId = (Guid)_gridComptes.CurrentRow.Cells["Id"].Value;

            using (var db = new LifeBalanceDBEntities())
            {
                var compte = db.ComptesFinanciers.FirstOrDefault(c => c.Id == compteId);
                if (compte != null)
                {
                    compte.EstArchive = !compte.EstArchive;
                    db.SaveChanges();
                }
            }
            ChargerComptes();
        }

        private void BtnSupprimerCompte_Click(object sender, EventArgs e)
        {
            if (_gridComptes.CurrentRow == null) return;
            Guid compteId = (Guid)_gridComptes.CurrentRow.Cells["Id"].Value;

            if (MessageBox.Show("Supprimer définitivement ce compte ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using (var db = new LifeBalanceDBEntities())
            {
                var compte = db.ComptesFinanciers.FirstOrDefault(c => c.Id == compteId);
                if (compte != null)
                {
                    db.ComptesFinanciers.Remove(compte);
                    db.SaveChanges();
                }
            }
            ChargerComptes();
        }
    }
}