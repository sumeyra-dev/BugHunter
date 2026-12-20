using System.Drawing;
using System.Windows.Forms;

namespace BugHunter.UI
{
    /// <summary>
    /// Uygulama genelindeki koyu lacivert, mor ve neon mavi siber guvenlik temasini yonetir.
    /// </summary>
    public static class ThemeManager
    {
        // Ana renk paleti
        public static readonly Color Background = Color.FromArgb(11, 16, 32);         // #0B1020
        public static readonly Color Surface = Color.FromArgb(19, 26, 48);            // #131A30
        public static readonly Color SurfaceAlt = Color.FromArgb(25, 34, 62);         // #19223E
        public static readonly Color CodeBackground = Color.FromArgb(8, 12, 24);      // #080C18
        public static readonly Color InputBackground = Color.FromArgb(15, 22, 42);    // #0F162A
        public static readonly Color Border = Color.FromArgb(42, 56, 96);             // #2A3860

        // Vurgu renkleri
        public static readonly Color NeonBlue = Color.FromArgb(0, 212, 255);          // #00D4FF
        public static readonly Color NeonBlueDark = Color.FromArgb(14, 116, 144);     // #0E7490
        public static readonly Color Purple = Color.FromArgb(124, 58, 237);           // #7C3AED
        public static readonly Color PurpleLight = Color.FromArgb(167, 139, 250);     // #A78BFA
        public static readonly Color Success = Color.FromArgb(16, 185, 129);          // #10B981
        public static readonly Color SuccessDark = Color.FromArgb(13, 62, 52);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);          // #F59E0B
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);            // #EF4444
        public static readonly Color DangerDark = Color.FromArgb(75, 24, 34);

        // Metin renkleri
        public static readonly Color TextPrimary = Color.FromArgb(241, 245, 249);     // #F1F5F9
        public static readonly Color TextSecondary = Color.FromArgb(148, 163, 184);   // #94A3B8
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);       // #64748B

        // Yazi tipleri
        public static readonly Font FontBrand = new Font("Segoe UI", 22F, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontHeading = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font FontBody = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font FontBodyBold = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font FontSmall = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font FontSmallBold = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font FontCode = new Font("Consolas", 10.5F, FontStyle.Regular);
        public static readonly Font FontKpi = new Font("Segoe UI", 20F, FontStyle.Bold);

        public static void ApplyFormTheme(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = TextPrimary;
            form.Font = FontBody;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 92, 246);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 40, 217);
            btn.BackColor = Purple;
            btn.ForeColor = Color.White;
            btn.Font = FontBodyBold;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleNeonButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = NeonBlue;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 180, 220);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 116, 144);
            btn.BackColor = Color.FromArgb(12, 74, 110);
            btn.ForeColor = Color.White;
            btn.Font = FontBodyBold;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Border;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 48, 86);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 28, 52);
            btn.BackColor = SurfaceAlt;
            btn.ForeColor = TextPrimary;
            btn.Font = FontBodyBold;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(153, 27, 27);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(127, 29, 29);
            btn.BackColor = Color.FromArgb(69, 19, 28);
            btn.ForeColor = Color.FromArgb(254, 202, 202);
            btn.Font = FontBodyBold;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.BackColor = InputBackground;
            txt.ForeColor = TextPrimary;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = FontBody;
        }

        public static void StyleCodeBox(RichTextBox rtb)
        {
            rtb.BackColor = CodeBackground;
            rtb.ForeColor = Color.FromArgb(125, 211, 252);
            rtb.Font = FontCode;
            rtb.BorderStyle = BorderStyle.None;
            rtb.ReadOnly = true;
            rtb.WordWrap = false;
            rtb.ScrollBars = RichTextBoxScrollBars.Both;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Surface;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Border;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 36;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 33, 61);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = NeonBlue;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontSmallBold;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.DefaultCellStyle.BackColor = Surface;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = FontBody;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(49, 46, 129);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 56);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
        }
    }
}
