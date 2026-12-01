using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormTaches : Form
    {
        private class TacheItem
        {
            public Guid Id { get; set; }
            public string Titre { get; set; }
            public int Priorite { get; set; }
            public override string ToString() => $"[P{Priorite}] {Titre}";
        }

        private Guid _colAFaireId;
        private Guid _colEnCoursId;
        private Guid _colTermineeId;
        private Guid? _tacheSelectionneeId;

        public FormTaches()
        {
            InitializeComponent();
            AssurerTableauEtColonnesStandard();
            ChargerTableaux();
            ConfigurerDragAndDrop();
            AttacherEvenements();
        }

        private void AssurerTableauEtColonnesStandard()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                var tableau = db.TableauxTaches.FirstOrDefault(t => t.UtilisateurId == uid);
                if (tableau == null)
                {
                    tableau = new TableauxTaches
                    {
                        Id = Guid.NewGuid(),
                        UtilisateurId = uid,
                        Nom = "Mon tableau Kanban",
                        DateCreation = DateTimeOffset.Now
                    };
                    db.TableauxTaches.Add(tableau);
                    db.SaveChanges();
                }

                var existantes = db.ColonnesTaches.Where(c => c.TableauId == tableau.Id).ToList();
                string[] nomsStandard = { "À faire", "En cours", "Terminée" };

                for (int i = 0; i < nomsStandard.Length; i++)
                {
                    if (!existantes.Any(c => c.Nom == nomsStandard[i]))
                    {
                        db.ColonnesTaches.Add(new ColonnesTaches
                        {
                            Id = Guid.NewGuid(),
                            TableauId = tableau.Id,
                            Nom = nomsStandard[i],
                            Position = i
                        });
                    }
                }

                db.SaveChanges();
            }
        }

        private void ChargerTableaux()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                var tableaux = db.TableauxTaches
                    .Where(t => t.UtilisateurId == uid)
                    .OrderBy(t => t.DateCreation)
                    .Select(t => new { t.Id, t.Nom })
                    .ToList();

                _cmbTableau.DataSource = tableaux;
                _cmbTableau.DisplayMember = "Nom";
                _cmbTableau.ValueMember = "Id";
            }

            ChargerColonnesEtTaches();
        }

        private void ChargerColonnesEtTaches()
        {
            if (!(_cmbTableau.SelectedValue is Guid tableauId))
                return;

            using (var db = new LifeBalanceDBEntities())
            {
                var colonnes = db.ColonnesTaches
                    .Where(c => c.TableauId == tableauId)
                    .OrderBy(c => c.Position)
                    .ToList();

                _colAFaireId = colonnes.FirstOrDefault(c => c.Nom == "À faire")?.Id ?? colonnes.First().Id;
                _colEnCoursId = colonnes.FirstOrDefault(c => c.Nom == "En cours")?.Id ?? colonnes.First().Id;
                _colTermineeId = colonnes.FirstOrDefault(c => c.Nom == "Terminée")?.Id ?? colonnes.Last().Id;

                RemplirListe(_lstAFaire, db, _colAFaireId);
                RemplirListe(_lstEnCours, db, _colEnCoursId);
                RemplirListe(_lstTerminee, db, _colTermineeId);
            }
        }

        private void RemplirListe(ListBox lst, LifeBalanceDBEntities db, Guid colonneId)
        {
            var items = db.Taches
                .Where(t => t.ColonneId == colonneId)
                .OrderBy(t => t.Position)
                .Select(t => new TacheItem
                {
                    Id = t.Id,
                    Titre = t.Titre,
                    Priorite = t.Priorite
                })
                .ToList();

            lst.Items.Clear();
            foreach (var item in items)
            {
                lst.Items.Add(item);
            }
        }

        private void ConfigurerDragAndDrop()
        {
            ConfigurerListeDrag(_lstAFaire, _colAFaireId);
            ConfigurerListeDrag(_lstEnCours, _colEnCoursId);
            ConfigurerListeDrag(_lstTerminee, _colTermineeId);
        }

        private void ConfigurerListeDrag(ListBox lst, Guid colonneCibleFallback)
        {
            lst.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && lst.SelectedItem is TacheItem item)
                {
                    _tacheSelectionneeId = item.Id;
                    _txtTitre.Text = item.Titre;
                    _numPriorite.Value = item.Priorite;
                    lst.DoDragDrop(item, DragDropEffects.Move);
                }
            };

            lst.SelectedIndexChanged += (s, e) =>
            {
                if (lst.SelectedItem is TacheItem item)
                {
                    _tacheSelectionneeId = item.Id;
                    _txtTitre.Text = item.Titre;
                    _numPriorite.Value = item.Priorite;
                }
            };

            lst.DragEnter += (s, e) =>
            {
                if (e.Data.GetDataPresent(typeof(TacheItem)))
                    e.Effect = DragDropEffects.Move;
            };

            lst.DragDrop += (s, e) =>
            {
                if (!(e.Data.GetData(typeof(TacheItem)) is TacheItem item))
                    return;

                Guid cibleId = lst == _lstAFaire ? _colAFaireId : (lst == _lstEnCours ? _colEnCoursId : _colTermineeId);
                DeplacerTacheVersColonne(item.Id, cibleId);
            };
        }

        private void DeplacerTacheVersColonne(Guid tacheId, Guid nouvelleColonneId)
        {
            using (var db = new LifeBalanceDBEntities())
            {
                var tache = db.Taches.FirstOrDefault(t => t.Id == tacheId);
                if (tache == null)
                    return;

                int maxPos = db.Taches
                    .Where(t => t.ColonneId == nouvelleColonneId)
                    .Select(t => (int?)t.Position)
                    .Max() ?? 0;

                tache.ColonneId = nouvelleColonneId;
                tache.Position = maxPos + 1;
                if (nouvelleColonneId == _colTermineeId)
                {
                    tache.DateCompletion = tache.DateCompletion ?? DateTimeOffset.Now;
                }
                else
                {
                    tache.DateCompletion = null;
                }

                db.SaveChanges();
            }

            ChargerColonnesEtTaches();
        }

        private void AttacherEvenements()
        {
            _cmbTableau.SelectedIndexChanged += (s, e) => ChargerColonnesEtTaches();
            _btnAjouter.Click += BtnAjouter_Click;
            _btnModifier.Click += BtnModifier_Click;
            _btnSupprimer.Click += BtnSupprimer_Click;
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtTitre.Text))
                return;

            int maxPos = 0;
            using (var db = new LifeBalanceDBEntities())
            {
                maxPos = db.Taches
                    .Where(t => t.ColonneId == _colAFaireId)
                    .Select(t => (int?)t.Position)
                    .Max() ?? 0;

                db.Taches.Add(new Taches
                {
                    Id = Guid.NewGuid(),
                    ColonneId = _colAFaireId,
                    Titre = _txtTitre.Text.Trim(),
                    Priorite = (int)_numPriorite.Value,
                    Position = maxPos + 1,
                    DateCreation = DateTimeOffset.Now
                });
                db.SaveChanges();
            }

            _txtTitre.Clear();
            _tacheSelectionneeId = null;
            ChargerColonnesEtTaches();
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            if (!_tacheSelectionneeId.HasValue || string.IsNullOrWhiteSpace(_txtTitre.Text))
                return;

            using (var db = new LifeBalanceDBEntities())
            {
                var tache = db.Taches.FirstOrDefault(t => t.Id == _tacheSelectionneeId.Value);
                if (tache != null)
                {
                    tache.Titre = _txtTitre.Text.Trim();
                    tache.Priorite = (int)_numPriorite.Value;
                    db.SaveChanges();
                }
            }

            ChargerColonnesEtTaches();
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (!_tacheSelectionneeId.HasValue)
                return;

            if (MessageBox.Show("Supprimer cette tâche ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (var db = new LifeBalanceDBEntities())
            {
                var tache = db.Taches.FirstOrDefault(t => t.Id == _tacheSelectionneeId.Value);
                if (tache != null)
                {
                    db.Taches.Remove(tache);
                    db.SaveChanges();
                }
            }

            _txtTitre.Clear();
            _tacheSelectionneeId = null;
            ChargerColonnesEtTaches();
        }
    }
}