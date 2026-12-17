using System.Drawing.Drawing2D;
using XPoker.Enums;
using XPoker.Models;

namespace WF_XPoker
{
    // Visual playing card; click toggles selection
    public class CardControl : Control
    {
        private const int Lift = 14;

        public CardControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.StandardClick, true);
            BackColor = Color.Transparent;
            Size = new Size(80, 130);
            Cursor = Cursors.Hand;
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public ICard? Card { get; set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool Selected { get; set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool InCombo { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Card == null)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int top = Selected ? 0 : Lift;
            Rectangle rect = new(1, top, Width - 3, Height - Lift - 2);

            using GraphicsPath path = RoundedRect(rect, 10);
            using SolidBrush shadow = new(Color.FromArgb(70, 0, 0, 0));
            g.FillRectangle(shadow, rect.X + 3, rect.Y + 4, rect.Width, rect.Height);
            using SolidBrush fill = new(Color.FromArgb(252, 250, 242));
            g.FillPath(fill, path);

            Color border = InCombo ? Color.Gold : Selected ? Color.DodgerBlue : Color.Gray;
            using Pen pen = new(border, InCombo || Selected ? 3F : 1.5F);
            g.DrawPath(pen, path);

            bool red = Card.Suit is Suit.Hearts or Suit.Diamonds;
            Color ink = Card.Suit == Suit.Wild ? Color.Purple : red ? Color.Firebrick : Color.FromArgb(30, 30, 30);
            string rank = Card.GetRankStr();
            string suit = Card.GetSuitChar().ToString();

            using Brush brush = new SolidBrush(ink);
            using Font small = new("Segoe UI", 13F, FontStyle.Bold);
            using Font big = new("Segoe UI Symbol", 30F, FontStyle.Regular);
            g.DrawString(rank, small, brush, rect.X + 6, rect.Y + 4);
            g.DrawString(suit, small, brush, rect.X + 6, rect.Y + 26);

            StringFormat center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(suit, big, brush, new RectangleF(rect.X, rect.Y + 20, rect.Width, rect.Height - 20), center);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath p = new();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
