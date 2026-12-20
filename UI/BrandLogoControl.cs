using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BugHunter.UI
{
    /// <summary>
    /// BUG HUNTER logosunu, alt basligini ve sloganini Windows Forms uzerinde cizen kontrol.
    /// </summary>
    public class BrandLogoControl : UserControl
    {
        private bool _compactMode = false;

        public bool CompactMode
        {
            get { return _compactMode; }
            set { _compactMode = value; Invalidate(); }
        }

        public BrandLogoControl()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Size = new Size(420, 88);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int emblemSize = _compactMode ? 44 : 60;
            int emblemX = 4;
            int emblemY = (Height - emblemSize) / 2;

            // Altigen siber kalkan rozeti
            PointF[] hex = new PointF[6];
            float cx = emblemX + emblemSize / 2f;
            float cy = emblemY + emblemSize / 2f;
            float r = emblemSize / 2f - 2f;
            for (int i = 0; i < 6; i++)
            {
                double angle = (System.Math.PI / 180.0) * (60 * i - 30);
                hex[i] = new PointF(
                    cx + r * (float)System.Math.Cos(angle),
                    cy + r * (float)System.Math.Sin(angle));
            }

            using (var grad = new LinearGradientBrush(
                new Rectangle(emblemX, emblemY, emblemSize, emblemSize),
                ThemeManager.Purple,
                ThemeManager.NeonBlue,
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillPolygon(grad, hex);
            }

            using (var pen = new Pen(ThemeManager.NeonBlue, 1.8f))
            {
                g.DrawPolygon(pen, hex);
            }

            // "</>" kod/bug sembolu
            using (var symbolFont = new Font("Consolas", _compactMode ? 12F : 16F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.White))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString("</>", symbolFont, brush, new RectangleF(emblemX, emblemY, emblemSize, emblemSize), sf);
            }

            int textX = emblemX + emblemSize + 14;
            int textY = _compactMode ? 8 : 10;

            using (var titleFont = new Font("Segoe UI", _compactMode ? 16F : 22F, FontStyle.Bold))
            using (var whiteBrush = new SolidBrush(ThemeManager.TextPrimary))
            using (var neonBrush = new SolidBrush(ThemeManager.NeonBlue))
            {
                SizeF bugSize = g.MeasureString("BUG ", titleFont);
                g.DrawString("BUG", titleFont, whiteBrush, textX, textY);
                g.DrawString("HUNTER", titleFont, neonBrush, textX + bugSize.Width - 6, textY);
            }

            if (_compactMode)
            {
                using (var subFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (var subBrush = new SolidBrush(ThemeManager.TextSecondary))
                {
                    g.DrawString("C# Coding & Debugging Challenge", subFont, subBrush, textX + 2, textY + 28);
                }
            }
            else
            {
                using (var subFont = new Font("Segoe UI", 9.5F, FontStyle.Regular))
                using (var subBrush = new SolidBrush(ThemeManager.TextSecondary))
                {
                    g.DrawString("C# Coding & Debugging Challenge", subFont, subBrush, textX + 2, textY + 35);
                }

                using (var tagFont = new Font("Consolas", 8.5F, FontStyle.Bold))
                using (var tagBrush = new SolidBrush(ThemeManager.PurpleLight))
                {
                    g.DrawString("FIND THE BUG. FIX THE CODE. LEVEL UP.", tagFont, tagBrush, textX + 2, textY + 55);
                }
            }
        }
    }
}
