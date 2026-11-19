using System;
using System.Drawing;
using System.Windows.Forms;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms
{
    /// <summary>
    /// MODÜL 1: ANA SAYFA (DASHBOARD)
    /// Toplam araç, müsait araç, kiradaki araç, toplam müşteri ve aktif kiralama sayılarını
    /// koleksiyonlardan dinamik olarak hesaplayıp gösteren özet ekranı.
    /// </summary>
    public class DashboardControl : UserControl
    {
        private readonly RentalManager _manager;
        private readonly Action<int> _navigateToModule;

        private Label _lblTotalVehicles;
        private Label _lblAvailableVehicles;
        private Label _lblRentedVehicles;
        private Label _lblTotalCustomers;
        private Label _lblActiveRentals;
        private Label _lblTotalRevenue;
        private DataGridView _dgvRecentRentals;
        private DataGridView _dgvAvailableFleet;

        public DashboardControl(RentalManager manager, Action<int> navigateToModule)
        {
            _manager = manager;
            _navigateToModule = navigateToModule;
            Dock = DockStyle.Fill;
            BackColor = UiTheme.ContentBg;

            BuildUi();
            _manager.DataChanged += (s, e) => RefreshDashboard();
            RefreshDashboard();
        }

        private void BuildUi()
        {
            // Üst Başlık ve Hızlı Erişim Butonları
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                Padding = new Padding(22, 12, 22, 8),
                BackColor = UiTheme.HeaderBg
            };

            Label lblTitle = new Label
            {
                Text = "Ana Sayfa — Sistem Özeti (Dashboard)",
                Font = UiTheme.TitleFont,
                ForeColor = UiTheme.TextLight,
                AutoSize = true,
                Location = new Point(22, 16)
            };
            headerPanel.Controls.Add(lblTitle);

            Button btnQuickRent = UiTheme.CreateActionButton("+ Yeni Kiralama", UiTheme.ActionBlue, 150, 36);
            btnQuickRent.Click += (s, e) => _navigateToModule(3);
            headerPanel.Controls.Add(btnQuickRent);

            Button btnQuickReturn = UiTheme.CreateActionButton("↺ Araç İade Al", UiTheme.SuccessGreen, 150, 36);
            btnQuickReturn.Click += (s, e) => _navigateToModule(4);
            headerPanel.Controls.Add(btnQuickReturn);

            headerPanel.Resize += (s, e) =>
            {
                btnQuickReturn.Location = new Point(headerPanel.Width - btnQuickReturn.Width - 22, 14);
                btnQuickRent.Location = new Point(btnQuickReturn.Left - btnQuickRent.Width - 10, 14);
            };

            // Ana İçerik Alanı
            Panel bodyPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // 6'lı Özet İstatistik Kartları (TableLayoutPanel)
            TableLayoutPanel cardsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 115,
                ColumnCount = 6,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            for (int i = 0; i < 6; i++)
                cardsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));

            cardsGrid.Controls.Add(CreateStatCard("TOPLAM ARAÇ", out _lblTotalVehicles, Color.FromArgb(56, 189, 248), "Filodaki tüm araçlar"), 0, 0);
            cardsGrid.Controls.Add(CreateStatCard("MÜSAİT ARAÇ", out _lblAvailableVehicles, Color.FromArgb(52, 211, 153), "Kiralanabilir durumda"), 1, 0);
            cardsGrid.Controls.Add(CreateStatCard("KİRADAKİ ARAÇ", out _lblRentedVehicles, Color.FromArgb(248, 113, 113), "Şu an müşteride"), 2, 0);
            cardsGrid.Controls.Add(CreateStatCard("TOPLAM MÜŞTERİ", out _lblTotalCustomers, Color.FromArgb(167, 139, 250), "Kayıtlı müşteri sayısı"), 3, 0);
            cardsGrid.Controls.Add(CreateStatCard("AKTİF KİRALAMA", out _lblActiveRentals, Color.FromArgb(251, 191, 36), "Devam eden sözleşme"), 4, 0);
            cardsGrid.Controls.Add(CreateStatCard("TOPLAM CİRO", out _lblTotalRevenue, Color.FromArgb(45, 212, 191), "Kiralama gelir toplamı"), 5, 0);

            // Alt Tablolar (Sol: Aktif ve Son Kiralamalar, Sağ: Müsait Araç Filosu)
            TableLayoutPanel tablesGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 14, 0, 0)
            };
            tablesGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tablesGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            // Sol Kart: Son Kiralama Kayıtları
            Panel leftCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Margin = new Padding(0, 0, 8, 0),
                Padding = new Padding(14)
            };
            UiTheme.AttachCardBorder(leftCard, UiTheme.PrimaryBlue);
            Label lblLeftTitle = new Label
            {
                Text = "Güncel Kiralama Hareketleri",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.PrimaryBlue,
                Dock = DockStyle.Top,
                Height = 30
            };
            _dgvRecentRentals = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleDataGridView(_dgvRecentRentals);
            _dgvRecentRentals.Columns.Add("Id", "No");
            _dgvRecentRentals.Columns["Id"].FillWeight = 36;
            _dgvRecentRentals.Columns.Add("Customer", "Müşteri");
            _dgvRecentRentals.Columns["Customer"].FillWeight = 95;
            _dgvRecentRentals.Columns.Add("Vehicle", "Plaka / Araç");
            _dgvRecentRentals.Columns["Vehicle"].FillWeight = 138;
            _dgvRecentRentals.Columns.Add("Days", "Süre");
            _dgvRecentRentals.Columns["Days"].FillWeight = 52;
            _dgvRecentRentals.Columns.Add("Total", "Tutar");
            _dgvRecentRentals.Columns["Total"].FillWeight = 82;
            _dgvRecentRentals.Columns.Add("Status", "Durum");
            _dgvRecentRentals.Columns["Status"].FillWeight = 96;
            leftCard.Controls.Add(_dgvRecentRentals);
            leftCard.Controls.Add(lblLeftTitle);

            // Sağ Kart: Hemen Kiralanabilir Müsait Araçlar
            Panel rightCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Margin = new Padding(8, 0, 0, 0),
                Padding = new Padding(14)
            };
            UiTheme.AttachCardBorder(rightCard, UiTheme.SuccessGreen);
            Label lblRightTitle = new Label
            {
                Text = "Müsait Araç Filosu (Kiralanabilir)",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.PrimaryBlue,
                Dock = DockStyle.Top,
                Height = 30
            };
            _dgvAvailableFleet = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleDataGridView(_dgvAvailableFleet);
            _dgvAvailableFleet.Columns.Add("Plate", "Plaka");
            _dgvAvailableFleet.Columns["Plate"].FillWeight = 86;
            _dgvAvailableFleet.Columns.Add("BrandModel", "Marka / Model");
            _dgvAvailableFleet.Columns["BrandModel"].FillWeight = 135;
            _dgvAvailableFleet.Columns.Add("Type", "Kategori");
            _dgvAvailableFleet.Columns["Type"].FillWeight = 80;
            _dgvAvailableFleet.Columns.Add("Rate", "Günlük");
            _dgvAvailableFleet.Columns["Rate"].FillWeight = 82;
            rightCard.Controls.Add(_dgvAvailableFleet);
            rightCard.Controls.Add(lblRightTitle);

            tablesGrid.Controls.Add(leftCard, 0, 0);
            tablesGrid.Controls.Add(rightCard, 1, 0);

            bodyPanel.Controls.Add(tablesGrid);
            bodyPanel.Controls.Add(cardsGrid);

            Controls.Add(bodyPanel);
            Controls.Add(headerPanel);
        }

        private Panel CreateStatCard(string title, out Label valueLabel, Color accentColor, string subtitle)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Margin = new Padding(5),
                Padding = new Padding(12, 10, 12, 10)
            };

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = accentColor
            };

            Label lblHead = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(12, 12),
                AutoSize = true
            };

            valueLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(10, 32),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                ForeColor = UiTheme.NeutralGray,
                Location = new Point(12, 74),
                AutoSize = true
            };

            card.Controls.Add(topBar);
            card.Controls.Add(lblHead);
            card.Controls.Add(valueLabel);
            card.Controls.Add(lblSub);
            UiTheme.AttachCardBorder(card);
            return card;
        }

        public void RefreshDashboard()
        {
            // Değerler sabit metin değil, doğrudan koleksiyonlardan hesaplanır
            _lblTotalVehicles.Text = _manager.GetTotalVehicleCount().ToString();
            _lblAvailableVehicles.Text = _manager.GetAvailableVehicleCount().ToString();
            _lblRentedVehicles.Text = _manager.GetRentedVehicleCount().ToString();
            _lblTotalCustomers.Text = _manager.GetTotalCustomerCount().ToString();
            _lblActiveRentals.Text = _manager.GetActiveRentalCount().ToString();
            _lblTotalRevenue.Text = string.Format("{0:N0} ₺", _manager.GetTotalRevenue());

            _dgvRecentRentals.Rows.Clear();
            foreach (Rental r in _manager.GetAllRentals())
            {
                int idx = _dgvRecentRentals.Rows.Add(
                    "#" + r.Id,
                    r.Customer.FullName,
                    string.Format("{0} ({1} {2})", r.Vehicle.PlateNumber, r.Vehicle.Brand, r.Vehicle.Model),
                    r.TotalDays + " Gün",
                    string.Format("{0:N2} ₺", r.TotalPrice),
                    r.StatusText
                );
                if (r.Status == RentalStatus.Aktif)
                    _dgvRecentRentals.Rows[idx].Cells["Status"].Style.ForeColor = UiTheme.WarningAmber;
                else
                    _dgvRecentRentals.Rows[idx].Cells["Status"].Style.ForeColor = UiTheme.SuccessGreen;
            }

            _dgvAvailableFleet.Rows.Clear();
            foreach (Vehicle v in _manager.GetAvailableVehicles())
            {
                _dgvAvailableFleet.Rows.Add(
                    v.PlateNumber,
                    string.Format("{0} {1} ({2})", v.Brand, v.Model, v.Year),
                    v.VehicleType,
                    string.Format("{0:N2} ₺", v.DailyRate)
                );
            }
        }
    }
}
