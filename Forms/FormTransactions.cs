using System;
using System.Linq;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormTransactions : Form
    {
        public FormTransactions()
        {
            InitializeComponent();
            ThemeLifeBalance.StyliserGrille(_gridTransactions);
            _cmbType.SelectedIndexChanged += (s, e) => ChargerCategoriesSelonType();
            _btnEnregistrer.Click += BtnEnregistrer_Click;
            ChargerComptesCategoriesEtTransactions();
        }

        private void ChargerComptesCategoriesEtTransactions()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                _cmbCompte.DataSource = db.ComptesFinanciers
                    .Where(c => c.UtilisateurId == uid && !c.EstArchive)
                    .OrderBy(c => c.Nom)
                    .Select(c => new { c.Id, c.Nom })
                    .ToList();
                _cmbCompte.DisplayMember = "Nom";
                _cmbCompte.ValueMember = "Id";
            }

            ChargerCategoriesSelonType();
            ChargerTransactions();
        }

        private void ChargerCategoriesSelonType()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;
            int typeSelectionne = _cmbType.SelectedIndex; 

            using (var db = new LifeBalanceDBEntities())
            {
                _cmbCategorie.DataSource = db.Categories
                    .Where(cat => cat.UtilisateurId == uid && cat.TypeCategorie == typeSelectionne)
                    .OrderBy(cat => cat.Nom)
                    .Select(cat => new { cat.Id, cat.Nom })
                    .ToList();
                _cmbCategorie.DisplayMember = "Nom";
                _cmbCategorie.ValueMember = "Id";
            }
        }

        private void ChargerTransactions()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                _gridTransactions.DataSource = db.TransactionsFinancieres
                    .Where(tr => tr.ComptesFinanciers.UtilisateurId == uid)
                    .OrderByDescending(tr => tr.DateTransaction)
                    .ThenByDescending(tr => tr.DateCreation)
                    .Select(tr => new
                    {
                        tr.Id,
                        Compte = tr.ComptesFinanciers.Nom,
                        Categorie = tr.Categories.Nom,
                        Type = tr.Type == 0 ? "Revenu" : "Depense",
                        tr.Montant,
                        tr.Description,
                        tr.DateTransaction
                    })
                    .ToList();
            }

            if (_gridTransactions.Columns["Id"] != null)
            {
                _gridTransactions.Columns["Id"].Visible = false;
            }
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!(_cmbCompte.SelectedValue is Guid) || !(_cmbCategorie.SelectedValue is Guid))
            {
                MessageBox.Show(
                    "Veuillez sélectionner un compte et une catégorie correspondant au type choisi.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtDescription.Text))
            {
                MessageBox.Show("Veuillez saisir une description.", "Validation");
                return;
            }

            int typeVal = _cmbType.SelectedIndex;

            using (var db = new LifeBalanceDBEntities())
            {
                db.TransactionsFinancieres.Add(new TransactionsFinancieres
                {
                    Id = Guid.NewGuid(),
                    CompteFinancierId = (Guid)_cmbCompte.SelectedValue,
                    CategorieId = (Guid)_cmbCategorie.SelectedValue,
                    Type = typeVal,
                    Montant = _numMontant.Value,
                    Description = _txtDescription.Text.Trim(),
                    DateTransaction = DateTime.Today,
                    DateCreation = DateTimeOffset.Now
                });

                db.SaveChanges();
            }

            _txtDescription.Clear();
            ChargerTransactions();
        }

        private void BtnModifierTransaction_Click(object sender, EventArgs e)
        {
            if (_gridTransactions.CurrentRow == null) return;
            Guid txId = (Guid)_gridTransactions.CurrentRow.Cells["Id"].Value;

            using (var db = new LifeBalanceDBEntities())
            {
                var tx = db.TransactionsFinancieres.FirstOrDefault(t => t.Id == txId);
                if (tx != null)
                {
                    tx.Montant = _numMontant.Value;
                    tx.Description = _txtDescription.Text.Trim();
                    db.SaveChanges();
                }
            }
            ChargerTransactions();
        }

        private void BtnAnnulerTransaction_Click(object sender, EventArgs e)
        {
            if (_gridTransactions.CurrentRow == null) return;
            Guid txId = (Guid)_gridTransactions.CurrentRow.Cells["Id"].Value;

            if (MessageBox.Show("Annuler et supprimer cette transaction ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (var db = new LifeBalanceDBEntities())
            {
                var tx = db.TransactionsFinancieres.FirstOrDefault(t => t.Id == txId);
                if (tx != null)
                {
                    db.TransactionsFinancieres.Remove(tx);
                    db.SaveChanges();
                }
            }
            ChargerTransactions();
        }
    }
}