using System;
using System.Linq;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormHabitudes : Form
    {
        public FormHabitudes()
        {
            InitializeComponent();
            _btnAjouter.Click += BtnAjouter_Click;
            _btnValiderJour.Click += BtnValiderJour_Click;
            ChargerHabitudes();
        }

        private void ChargerHabitudes()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                _gridHabitudes.DataSource = db.Habitudes
                    .Where(h => h.UtilisateurId == uid)
                    .OrderBy(h => h.Nom)
                    .Select(h => new
                    {
                        h.Id,
                        h.Nom,
                        Frequence = h.Frequence == 0 ? "Quotidienne" : (h.Frequence == 1 ? "Hebdomadaire" : "Mensuelle"),
                        h.DateDebut,
                        h.EstActive,
                        NbRealisations = h.RealisationsHabitudes.Count()
                    })
                    .ToList();
            }

            if (_gridHabitudes.Columns["Id"] != null)
            {
                _gridHabitudes.Columns["Id"].Visible = false;
            }
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtNom.Text))
                return;

            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                db.Habitudes.Add(new Habitudes
                {
                    Id = Guid.NewGuid(),
                    UtilisateurId = uid,
                    Nom = _txtNom.Text.Trim(),
                    Frequence = _cmbFrequence.SelectedIndex,
                    DateDebut = DateTime.Today,
                    EstActive = true
                });

                db.SaveChanges();
            }

            _txtNom.Clear();
            ChargerHabitudes();
        }

        private void BtnValiderJour_Click(object sender, EventArgs e)
        {
            if (_gridHabitudes.CurrentRow == null)
                return;

            var habitudeId = (Guid)_gridHabitudes.CurrentRow.Cells["Id"].Value;
            var aujourdHui = DateTime.Today;

            using (var db = new LifeBalanceDBEntities())
            {
                bool dejaRealisee = db.RealisationsHabitudes
                    .Any(r => r.HabitudeId == habitudeId && r.RealiseLe == aujourdHui);

                if (dejaRealisee)
                {
                    MessageBox.Show("Cette habitude est déjà validée pour aujourd'hui.", "Déjà validée");
                    return;
                }

                db.RealisationsHabitudes.Add(new RealisationsHabitudes
                {
                    Id = Guid.NewGuid(),
                    HabitudeId = habitudeId,
                    RealiseLe = aujourdHui
                });

                db.SaveChanges();
            }

            ChargerHabitudes();
        }

        private void BtnArchiverHabitude_Click(object sender, EventArgs e)
        {
            if (_gridHabitudes.CurrentRow == null) return;
            Guid habId = (Guid)_gridHabitudes.CurrentRow.Cells["Id"].Value;

            using (var db = new LifeBalanceDBEntities())
            {
                var hab = db.Habitudes.FirstOrDefault(h => h.Id == habId);
                if (hab != null)
                {
                    hab.EstActive = !hab.EstActive;
                    db.SaveChanges();
                }
            }
            ChargerHabitudes();
        }

        private void BtnSupprimerHabitude_Click(object sender, EventArgs e)
        {
            if (_gridHabitudes.CurrentRow == null) return;
            Guid habId = (Guid)_gridHabitudes.CurrentRow.Cells["Id"].Value;

            if (MessageBox.Show("Supprimer cette habitude ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (var db = new LifeBalanceDBEntities())
            {
                var hab = db.Habitudes.FirstOrDefault(h => h.Id == habId);
                if (hab != null)
                {
                    db.Habitudes.Remove(hab);
                    db.SaveChanges();
                }
            }
            ChargerHabitudes();
        }
    }
}