using System;
using System.Drawing;
using System.Windows.Forms;

namespace VehicleRentalSystem.Forms
{
    /// <summary>
    /// Tüm modül ekranlarında ortak kullanılan renk paleti, yazı tipleri ve tablo (DataGridView) biçimlendirme yardımcısı.
    /// </summary>
    public static class UiTheme
    {
        public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
        public static readonly Color ContentBg = Color.FromArgb(241, 245, 249);
        public static readonly Color CardBg = Color.White;
        public static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color SuccessGreen = Color.FromArgb(22, 163, 74);
        public static readonly Color WarningAmber = Color.FromArgb(217, 119, 6);
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        public static readonly Color NeutralGray = Color.FromArgb(100, 116, 139);
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);

        public static readonly Font TitleFont = new Font("Segoe UI", 15F, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font LabelFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font InputFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static Button CreateActionButton(string text, Color bgColor, int width = 135, int height = 36)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(width, height);
            btn.BackColor = bgColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6);
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgv.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.RowTemplate.Height = 32;
        }
    }
}
