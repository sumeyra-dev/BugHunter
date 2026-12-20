using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BugHunter.UI
{
    /// <summary>
    /// Modern kart gorunumu saglayan, kenarlikli ve istege bagli ust vurgu seritli panel kontrolu.
    /// </summary>
    public class RoundedPanel : Panel
    {
        private Color _borderColor = Color.FromArgb(42, 56, 96);
        private Color _accentColor = Color.Empty;
        private int _borderRadius = 10;
        private int _borderThickness = 1;
        private int _accentTopHeight = 0;

        [Category("Appearance")]
        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color AccentColor
        {
            get { return _accentColor; }
            set { _accentColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public int BorderRadius
        {
            get { return _borderRadius; }
            set { _borderRadius = value < 0 ? 0 : value; Invalidate(); }
        }

        [Category("Appearance")]
        public int BorderThickness
        {
            get { return _borderThickness; }
            set { _borderThickness = value < 0 ? 0 : value; Invalidate(); }
        }

        [Category("Appearance")]
        public int AccentTopHeight
        {
            get { return _accentTopHeight; }
            set { _accentTopHeight = value < 0 ? 0 : value; Invalidate(); }
        }

        public RoundedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = ThemeManager.Surface;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 2 || rect.Height <= 2) return;

            if (_accentTopHeight > 0 && !_accentColor.IsEmpty)
            {
                using (var brush = new SolidBrush(_accentColor))
                {
                    g.FillRectangle(brush, new Rectangle(0, 0, Width, _accentTopHeight));
                }
            }

            if (_borderThickness > 0)
            {
                using (var path = CreateRoundedRect(rect, _borderRadius))
                using (var pen = new Pen(_borderColor, _borderThickness))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        private GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int diameter = radius * 2;
            if (diameter > bounds.Width) diameter = bounds.Width;
            if (diameter > bounds.Height) diameter = bounds.Height;

            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
