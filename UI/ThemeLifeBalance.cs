using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LifeBalance
{
    public static class ThemeLifeBalance
    {
        public static readonly Color FondPrincipal = Color.FromArgb(244, 247, 251);
        public static readonly Color FondCarte = Color.FromArgb(255, 255, 255);
        public static readonly Color FondSurvol = Color.FromArgb(239, 246, 255);
        public static readonly Color FondColonne = Color.FromArgb(248, 250, 252);
        public static readonly Color Bordure = Color.FromArgb(226, 232, 240);
        public static readonly Color BordureFocus = Color.FromArgb(59, 130, 246);

        public static readonly Color TextePrincipal = Color.FromArgb(15, 23, 42);
        public static readonly Color TexteSecondaire = Color.FromArgb(100, 116, 139);

        public static readonly Color AccentBleu = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentBleuClair = Color.FromArgb(219, 234, 254);
        public static readonly Color AccentVert = Color.FromArgb(16, 185, 129);
        public static readonly Color AccentVertClair = Color.FromArgb(209, 250, 229);
        public static readonly Color AccentAmbre = Color.FromArgb(217, 119, 6);
        public static readonly Color AccentAmbreClair = Color.FromArgb(254, 243, 199);
        public static readonly Color AccentRouge = Color.FromArgb(220, 38, 38);
        public static readonly Color AccentRougeClair = Color.FromArgb(254, 226, 226);

        public static GraphicsPath CreerCheminArrondi(Rectangle rect, int rayon)
        {
            var path = new GraphicsPath();
            int d = rayon * 2;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DessinerCarte(Panel panel, Graphics g, Color couleurBordure, int epaisseur = 1, int rayon = 10)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            if (rect.Width <= 2 || rect.Height <= 2) return;

            using (var path = CreerCheminArrondi(rect, rayon))
            using (var brush = new SolidBrush(panel.BackColor))
            using (var pen = new Pen(couleurBordure, epaisseur))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
        }

        public static void StyliserBoutonPrimaire(Button btn, Color couleurFond)
        {
            StyliserBoutonArrondi(btn, couleurFond, Color.White, 8);
        }

        public static void StyliserBoutonArrondi(Button btn, Color couleurFond, Color couleurTexte, int rayon = 8)
        {
            btn.BackColor = couleurFond;
            btn.ForeColor = couleurTexte;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.Resize += (s, e) =>
            {
                if (btn.Width > 2 && btn.Height > 2)
                {
                    using (var path = CreerCheminArrondi(new Rectangle(0, 0, btn.Width, btn.Height), rayon))
                    {
                        btn.Region = new Region(path);
                    }
                }
            };
        }

        public static void StyliserGrille(DataGridView grid)
        {
            grid.BackgroundColor = FondCarte;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Bordure;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 38;
            grid.RowTemplate.Height = 34;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TexteSecondaire;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            grid.DefaultCellStyle.BackColor = FondCarte;
            grid.DefaultCellStyle.ForeColor = TextePrincipal;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.DefaultCellStyle.SelectionBackColor = AccentBleuClair;
            grid.DefaultCellStyle.SelectionForeColor = TextePrincipal;

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
        }
    }
}