using System;
using System.Linq;
using System.Windows.Forms;

namespace LifeBalance
{
    public partial class FormCategories : Form
    {
        public FormCategories()
        {
            InitializeComponent();
            _btnAjouter.Click += BtnAjouter_Click;
            ChargerCategories();
        }

        private void ChargerCategories()
        {
            Guid uid = SessionUtilisateur.UtilisateurId;

            using (var db = new LifeBalanceDBEntities())
            {
                _gridCategories.DataSource = db.Categories
                    .Where(c => c.UtilisateurId == uid)
                    .OrderBy(c => c.TypeCategorie)
                    .ThenBy(c => c.Nom)
                    .Select(c => new
                    {
                        c.Id,
                        c.Nom,
                        c.TypeCategorie
                    })
                    .ToList();
            }
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtNom.Text))
                return;

            Guid uid = SessionUtilisateur.UtilisateurId;
            string nom = _txtNom.Text.Trim();
            int typeCat = _cmbTypeCategorie.SelectedIndex;

            using (var db = new LifeBalanceDBEntities())
            {
                bool existe = db.Categories.Any(c =>
                    c.UtilisateurId == uid &&
                    c.Nom == nom &&
                    c.TypeCategorie == typeCat);

                if (existe)
                {
                    MessageBox.Show("Cette catégorie existe déjà pour ce type.", "Doublon");
                    return;
                }

                db.Categories.Add(new Categories
                {
                    Id = Guid.NewGuid(),
                    UtilisateurId = uid,
                    Nom = nom,
                    TypeCategorie = typeCat
                });
                db.SaveChanges();
            }

            _txtNom.Clear();
            ChargerCategories();
        }
    }
}