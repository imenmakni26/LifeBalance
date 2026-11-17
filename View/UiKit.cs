using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace LifeBalance
{
    public static class Theme
    {
        public static readonly Color Navy = Color.FromArgb(15, 23, 42);
        public static readonly Color NavyBlue = Color.FromArgb(30, 64, 175);
        public static readonly Color Blue = Color.FromArgb(37, 99, 235);
        public static readonly Color Teal = Color.FromArgb(20, 184, 166);
        public static readonly Color TealLight = Color.FromArgb(94, 234, 212);
        public static readonly Color Text = Color.FromArgb(30, 41, 59);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Border = Color.FromArgb(203, 213, 225);

        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    // ------------------------------------------------------------------
    //  Panneau de gauche : dégradé nuit, halo teal, logo, slogan
    // ------------------------------------------------------------------
    public class BrandPanel : Panel
    {
        public BrandPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            // Fond dégradé
            using (var br = new LinearGradientBrush(rect, Theme.Navy, Theme.NavyBlue, 70f))
                g.FillRectangle(br, rect);

            // Halo teal en haut à droite
            using (var gp = new GraphicsPath())
            {
                gp.AddEllipse(Width - 260, -150, 440, 440);
                using (var pg = new PathGradientBrush(gp))
                {
                    pg.CenterColor = Color.FromArgb(90, 20, 184, 166);
                    pg.SurroundColors = new[] { Color.FromArgb(0, 20, 184, 166) };
                    g.FillPath(pg, gp);
                }
            }

            // Logo (carré arrondi bleu -> teal + courbe de pouls)
            var logo = new Rectangle(40, 44, 44, 44);
            using (var path = Theme.RoundRect(logo, 12))
            using (var lg = new LinearGradientBrush(logo, Theme.Blue, Theme.Teal, 45f))
                g.FillPath(lg, path);
            using (var pen = new Pen(Color.White, 2.4f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, new[]
                {
                    new PointF(logo.X + 10, logo.Y + 22), new PointF(logo.X + 17, logo.Y + 22),
                    new PointF(logo.X + 21, logo.Y + 13), new PointF(logo.X + 26, logo.Y + 31),
                    new PointF(logo.X + 30, logo.Y + 22), new PointF(logo.X + 34, logo.Y + 22)
                });
            }
            var flags = TextFormatFlags.NoPadding;
            using (var f = new Font("Segoe UI", 15f, FontStyle.Bold))
                TextRenderer.DrawText(g, "LifeBalance", f, new Point(96, 53), Color.White, flags);

            // Slogan
            int y = Math.Max(150, Height / 3);
            using (var f = new Font("Segoe UI", 22f, FontStyle.Bold))
            {
                int lineH = f.Height;
                TextRenderer.DrawText(g, "Organiser sa vie,", f, new Point(40, y), Color.White, flags);
                Size sz = TextRenderer.MeasureText(g, "équilibrer", f, new Size(int.MaxValue, int.MaxValue), flags);
                TextRenderer.DrawText(g, "équilibrer", f, new Point(40, y + lineH), Theme.TealLight, flags);
                TextRenderer.DrawText(g, " son budget.", f, new Point(40 + sz.Width, y + lineH), Color.White, flags);
                y += lineH * 2 + 14;
            }

            using (var f = new Font("Segoe UI", 10.5f))
            {
                var r = new Rectangle(40, y, Width - 80, 60);
                TextRenderer.DrawText(g,
                    "Une application unique pour gérer vos tâches, habitudes, comptes, budgets et épargne.",
                    f, r, Color.FromArgb(203, 213, 225), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                y += 78;
            }

            // Points forts
            string[] features =
            {
                "Tableaux Kanban, habitudes et objectifs",
                "Comptes, budgets et paiements planifiés",
                "Données isolées par utilisateur"
            };
            using (var f = new Font("Segoe UI", 10f))
            using (var dot = new SolidBrush(Theme.TealLight))
            {
                foreach (var s in features)
                {
                    g.FillEllipse(dot, 42, y + 6, 8, 8);
                    TextRenderer.DrawText(g, s, f, new Point(62, y), Color.White, flags);
                    y += 30;
                }
            }

            using (var f = new Font("Segoe UI", 8.5f))
                TextRenderer.DrawText(g, "MVP · Novembre 2026", f,
                    new Point(40, Height - 36), Color.FromArgb(148, 163, 184), flags);
        }
    }

    // ------------------------------------------------------------------
    //  Conteneur arrondi pour un TextBox (bordure bleue au focus)
    // ------------------------------------------------------------------
    public class FieldBox : Panel
    {
        private bool _focused;

        public FieldBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            e.Control.Enter += (s, a) => { _focused = true; Invalidate(); };
            e.Control.Leave += (s, a) => { _focused = false; Invalidate(); };
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            foreach (Control c in Controls)
                if (c is TextBox) { c.Focus(); break; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);
            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var path = Theme.RoundRect(rect, 9))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(_focused ? Theme.Blue : Theme.Border, _focused ? 2f : 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }
    }

    // ------------------------------------------------------------------
    //  Bouton principal : dégradé bleu -> teal, coins arrondis, survol
    // ------------------------------------------------------------------
    public class GradientButton : Button
    {
        private bool _hover, _down;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ColorFrom { get; set; } = Theme.Blue;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ColorTo { get; set; } = Theme.Teal;

        public GradientButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);

            Color a = ColorFrom, b = ColorTo;
            if (!Enabled) { a = b = Color.FromArgb(148, 163, 184); }
            else if (_down) { a = ControlPaint.Dark(a, 0.1f); b = ControlPaint.Dark(b, 0.1f); }
            else if (_hover) { a = ControlPaint.Light(a, 0.2f); b = ControlPaint.Light(b, 0.2f); }

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Theme.RoundRect(rect, 10))
            using (var br = new LinearGradientBrush(rect, a, b, LinearGradientMode.Horizontal))
                g.FillPath(br, path);

            TextRenderer.DrawText(g, Text, Font, rect, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}