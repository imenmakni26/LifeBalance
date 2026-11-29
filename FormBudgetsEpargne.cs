using System;
using System.Linq;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormBudgetsEpargne : Form
    {
        public FormBudgetsEpargne()
        {
            InitializeComponent();
            ThemeLifeBalance.StyliserGrille(_gridBudgets);
            ThemeLifeBalance.StyliserGrille(_gridEpargne);
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnAjouterBudget, ThemeLifeBalance.AccentBleu);
            ThemeLifeBalance.StyliserBoutonPrimaire(_btnAjouterEpargne, ThemeLifeBalance.AccentVert);
            _btnAjouterBudget.Click += BtnAjouterBudget_Click;
            _btnAjouterEpargne.Click += BtnAjouterEpargne_Click;
            ChargerDonnees();
        }

        private void ChargerDonnees()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                _cmbCategorieBudget.DataSource = db.Categories
                    .Where(c => c.UtilisateurId == uid && c.TypeCategorie == 1)
                    .OrderBy(c => c.Nom)
                    .Select(c => new { c.Id, c.Nom })
                    .ToList();
                _cmbCategorieBudget.DisplayMember = "Nom";
                _cmbCategorieBudget.ValueMember = "Id";

                var budgets = db.Budgets
                    .Where(b => b.UtilisateurId == uid)
                    .OrderByDescending(b => b.DateDebut)
                    .ToList();

                _gridBudgets.DataSource = budgets.Select(b =>
                {
                    decimal consomme = db.TransactionsFinancieres
                        .Where(tr => tr.ComptesFinanciers.UtilisateurId == uid &&
                                     tr.Type == 1 &&
                                     tr.DateTransaction >= b.DateDebut &&
                                     tr.DateTransaction <= b.DateFin &&
                                     (!b.CategorieId.HasValue || tr.CategorieId == b.CategorieId.Value))
                        .Select(tr => (decimal?)tr.Montant)
                        .Sum() ?? 0m;

                    return new
                    {
                        b.Id,
                        Categorie = b.Categories != null ? b.Categories.Nom : "Global",
                        b.MontantLimite,
                        Consomme = consomme,
                        Restant = b.MontantLimite - consomme,
                        b.DateDebut,
                        b.DateFin
                    };
                }).ToList();

                var objectifs = db.ObjectifsEpargne
                    .Where(o => o.UtilisateurId == uid)
                    .OrderByDescending(o => o.DateCreation)
                    .ToList();

                _gridEpargne.DataSource = objectifs.Select(o =>
                {
                    decimal epargneCumulee = o.ContributionsEpargne
                        .Select(ce => (decimal?)ce.Montant)
                        .Sum() ?? 0m;

                    return new
                    {
                        o.Id,
                        o.Nom,
                        o.MontantCible,
                        EpargneCumulee = epargneCumulee,
                        Restant = o.MontantCible - epargneCumulee,
                        o.DateCreation,
                        o.Statut
                    };
                }).ToList();
            }

            if (_gridBudgets.Columns["Id"] != null)
                _gridBudgets.Columns["Id"].Visible = false;
            if (_gridEpargne.Columns["Id"] != null)
                _gridEpargne.Columns["Id"].Visible = false;
        }

        private void BtnAjouterBudget_Click(object sender, EventArgs e)
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                var debut = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                var fin = debut.AddMonths(1).AddDays(-1);

                db.Budgets.Add(new Budgets
                {
                    Id = Guid.NewGuid(),
                    UtilisateurId = uid,
                    CategorieId = _cmbCategorieBudget.SelectedValue as Guid?,
                    MontantLimite = _numLimiteBudget.Value,
                    DateDebut = debut,
                    DateFin = fin
                });

                db.SaveChanges();
            }

            ChargerDonnees();
        }

        private void BtnAjouterEpargne_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtNomEpargne.Text))
                return;

            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                db.ObjectifsEpargne.Add(new ObjectifsEpargne
                {
                    Id = Guid.NewGuid(),
                    UtilisateurId = uid,
                    Nom = _txtNomEpargne.Text.Trim(),
                    MontantCible = _numCibleEpargne.Value,
                    DateCreation = DateTimeOffset.Now,
                    Statut = 0
                });

                db.SaveChanges();
            }

            _txtNomEpargne.Clear();
            ChargerDonnees();
        }
    }
}