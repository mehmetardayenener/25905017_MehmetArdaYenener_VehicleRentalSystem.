using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VehicleRentalSystem.Forms
{
    /// <summary>
    /// Modern Dengeli Koyu Tema (Balanced Slate Dark / Midnight Hybrid) ve Özel GDI+ Çizim Yardımcıları:
    /// Yuvarlatılmış köşeli kartlar, kenarlıklı tablolar ve hücre içi renkli durum rozetleri (Status Pills) sunar.
    /// </summary>
    public static class UiTheme
    {
        // Ana Zemin ve Paneller (Koyu Arduvaz / Gece Mavisi Tonları - Boğmayan Dengeli Koyu Tema)
        public static readonly Color SidebarBg = Color.FromArgb(11, 17, 32);        // #0B1120 Derin Gece Mavisi
        public static readonly Color SidebarHeaderBg = Color.FromArgb(7, 11, 22);   // #070B16
        public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);   // #2563EB Parlak Mavi
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);     // #1E293B

        public static readonly Color ContentBg = Color.FromArgb(18, 26, 42);        // #121A2A Dengeli Koyu Lacivert-Gri Zemin
        public static readonly Color HeaderBg = Color.FromArgb(26, 37, 58);         // #1A253A Üst Başlık Çubuğu
        public static readonly Color CardBg = Color.FromArgb(32, 45, 68);           // #202D44 Yükseltilmiş Kart Yüzeyi
        public static readonly Color CardBorder = Color.FromArgb(59, 82, 118);      // #3B5276 İnce Parlak Kart Çerçevesi
        public static readonly Color InputBg = Color.FromArgb(241, 245, 249);       // #F1F5F9 Yumuşak Buz Grisi (Yüksek Okunabilirlik)
        public static readonly Color InputFore = Color.FromArgb(15, 23, 42);        // #0F172A Koyu Metin

        // Vurgu Renkleri
        public static readonly Color PrimaryBlue = Color.FromArgb(56, 189, 248);    // #38BDF8 Açık Gök Mavisi (Başlık/Vurgu)
        public static readonly Color ActionBlue = Color.FromArgb(37, 99, 235);      // #2563EB Buton Mavisi
        public static readonly Color SuccessGreen = Color.FromArgb(16, 185, 129);   // #10B981 Zümrüt Yeşili
        public static readonly Color WarningAmber = Color.FromArgb(245, 158, 11);   // #F59E0B Kehribar Turuncu
        public static readonly Color DangerRed = Color.FromArgb(239, 68, 68);       // #EF4444 Mercan Kırmızısı
        public static readonly Color NeutralGray = Color.FromArgb(148, 163, 184);   // #94A3B8 Gümüş Gri Alt Metin
        public static readonly Color TextLight = Color.FromArgb(241, 245, 249);     // #F1F5F9 Kart Üzeri Açık Metin
        public static readonly Color TextDark = Color.FromArgb(241, 245, 249);

        public static readonly Font TitleFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font LabelFont = new Font("Segoe UI", 9.2F, FontStyle.Bold);
        public static readonly Font InputFont = new Font("Segoe UI", 9.8F, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI", 9.3F, FontStyle.Bold);

        public static Button CreateActionButton(string text, Color bgColor, int width = 135, int height = 36)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(width, height);
            btn.BackColor = bgColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = ControlPaint.Light(bgColor, 0.30f);
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bgColor, 0.12f);
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        public static void StyleInputControl(Control ctrl)
        {
            ctrl.BackColor = InputBg;
            ctrl.ForeColor = InputFore;
            ctrl.Font = InputFont;
        }

        /// <summary>
        /// Panellere modern ince çerçeve, hafif dikey renk geçişi (gradient) ve üst vurgu çizgisi çizer.
        /// </summary>
        public static void AttachCardBorder(Panel panel, Color? topAccent = null)
        {
            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using (LinearGradientBrush grad = new LinearGradientBrush(
                    new Rectangle(0, 0, Math.Max(1, panel.Width), Math.Max(1, panel.Height)),
                    Color.FromArgb(36, 50, 76),
                    Color.FromArgb(26, 37, 57),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(grad, r);
                }

                using (Pen borderPen = new Pen(CardBorder, 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, r);
                }

                if (topAccent.HasValue)
                {
                    using (LinearGradientBrush accentGrad = new LinearGradientBrush(
                        new Rectangle(0, 0, Math.Max(1, panel.Width), 4),
                        topAccent.Value,
                        ControlPaint.Light(topAccent.Value, 0.35f),
                        LinearGradientMode.Horizontal))
                    {
                        e.Graphics.FillRectangle(accentGrad, 0, 0, panel.Width, 4);
                    }
                }
            };
            panel.Resize += (s, e) => panel.Invalidate();
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(24, 34, 52);
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(48, 63, 88);
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Sütun Başlıkları (Kesilmeyi önlemek için 40px yükseklik ve dikey ortalama)
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 20, 36);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(125, 211, 252);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 4, 0);
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Satırlar
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(28, 39, 59);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(241, 245, 249);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 4, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(36, 49, 73);
            dgv.RowTemplate.Height = 34;

            // Durum (Status) sütunlarını renkli rozet (Badge/Pill) olarak çiz
            dgv.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                string colName = dgv.Columns[e.ColumnIndex].Name;
                if (colName != "Status" && colName != "ReturnTime")
                    return;

                string text = e.FormattedValue != null ? e.FormattedValue.ToString() : "";
                if (string.IsNullOrEmpty(text))
                    return;

                e.PaintBackground(e.CellBounds, true);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Color pillBg;
                Color pillFore = Color.White;

                if (text.Contains("Müsait") || text.Contains("Tamamlandı") || text.Contains("İade:"))
                    pillBg = Color.FromArgb(16, 185, 129); // Zümrüt Yeşili
                else if (text.Contains("Aktif"))
                    pillBg = Color.FromArgb(217, 119, 6);  // Kehribar
                else
                    pillBg = Color.FromArgb(220, 38, 38);  // Kırmızı (Kirada)

                int pillH = 22;
                int pillW = Math.Min(e.CellBounds.Width - 12, Math.Max(74, (int)e.Graphics.MeasureString(text, dgv.DefaultCellStyle.Font).Width + 18));
                int pillX = e.CellBounds.X + 6;
                int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;

                Rectangle pillRect = new Rectangle(pillX, pillY, pillW, pillH);
                using (GraphicsPath path = CreateRoundedRect(pillRect, 6))
                using (SolidBrush b = new SolidBrush(pillBg))
                {
                    e.Graphics.FillPath(b, path);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    new Font("Segoe UI", 8.3F, FontStyle.Bold),
                    pillRect,
                    pillFore,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                );

                e.Handled = true;
            };
        }

        private static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
