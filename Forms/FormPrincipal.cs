using System;
using System.Linq;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            ThemeLifeBalance.StyliserGrille(_gridApercu);
            AttacherEvenements();
            ChargerIndicateurs();
        }

        private void AttacherEvenements()
        {
            _btnDashboard.Click += (s, e) => ChargerIndicateurs();
            _btnTaches.Click += (s, e) => OuvrirFormulaire(new FormTaches());
            _btnHabitudes.Click += (s, e) => OuvrirFormulaire(new FormHabitudes());
            _btnComptes.Click += (s, e) => OuvrirFormulaire(new FormComptes());
            _btnTransactions.Click += (s, e) => OuvrirFormulaire(new FormTransactions());
            _btnBudgetsEpargne.Click += (s, e) => OuvrirFormulaire(new FormBudgetsEpargne());
            _btnCategories.Click += (s, e) => OuvrirFormulaire(new FormCategories());
            _btnActualiser.Click += (s, e) => ChargerIndicateurs();
            _btnDeconnexion.Click += BtnDeconnexion_Click;
        }

        private void BtnDeconnexion_Click(object sender, EventArgs e)
        {
            SessionUtilisateur.FermerSession();
            Close();
        }

        private void ChargerIndicateurs()
        {
            try
            {
                Guid uid = SessionUtilisateur.UtilisateurId;
                _lblTitrePage.Text = $"Vue d'ensemble — {SessionUtilisateur.NomAffichage}";

                using (var db = new LifeBalanceDBEntities())
                {
                    int nbTachesActives = db.Taches.Count(t =>
                        t.ColonnesTaches.TableauxTaches.UtilisateurId == uid &&
                        t.DateCompletion == null);

                    int nbHabitudesActives = db.Habitudes.Count(h =>
                        h.UtilisateurId == uid &&
                        h.EstActive);

                    var comptesActifs = db.ComptesFinanciers
                        .Where(c => c.UtilisateurId == uid && !c.EstArchive)
                        .ToList();

                    decimal soldeTotal = 0m;
                    foreach (var compte in comptesActifs)
                    {
                        decimal revenus = compte.TransactionsFinancieres
                            .Where(tr => tr.Type == 0)
                            .Select(tr => (decimal?)tr.Montant)
                            .Sum() ?? 0m;

                        decimal depenses = compte.TransactionsFinancieres
                            .Where(tr => tr.Type == 1)
                            .Select(tr => (decimal?)tr.Montant)
                            .Sum() ?? 0m;

                        soldeTotal += compte.SoldeInitial + revenus - depenses;
                    }

                    int nbBudgets = db.Budgets.Count(b => b.UtilisateurId == uid);

                    _lblValeurTaches.Text = nbTachesActives.ToString();
                    _lblValeurHabitudes.Text = nbHabitudesActives.ToString();
                    _lblValeurSolde.Text = $"{soldeTotal:N3} TND";
                    _lblValeurBudget.Text = nbBudgets.ToString();

                    _gridApercu.DataSource = db.Taches
                        .Where(t => t.ColonnesTaches.TableauxTaches.UtilisateurId == uid)
                        .OrderByDescending(t => t.DateCreation)
                        .Take(10)
                        .Select(t => new
                        {
                            t.Titre,
                            Colonne = t.ColonnesTaches.Nom,
                            t.Priorite,
                            t.DateEcheance
                        })
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement du tableau de bord :\n" + ex.Message,
                    "LifeBalance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void OuvrirFormulaire(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }
            ChargerIndicateurs();
        }
    }
}