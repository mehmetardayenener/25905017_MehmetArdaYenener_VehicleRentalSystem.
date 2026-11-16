using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms
{
    /// <summary>
    /// MODÜL 4: ARAÇ KİRALAMA
    /// Müşteri ve yalnızca müsait durumdaki araçların seçilmesi, başlangıç/bitiş tarihlerinin girilmesi,
    /// polimorfik ücretin anlık hesaplanması ve kiralama kaydının oluşturulmasını yönetir.
    /// </summary>
    public class RentalCreationControl : UserControl
    {
        private readonly RentalManager _manager;

        private ComboBox _cmbCustomer;
        private ComboBox _cmbAvailableVehicle;
        private DateTimePicker _dtpStart;
        private DateTimePicker _dtpEnd;
        private Label _lblDaysCount;
        private Label _lblPricingFormula;
        private Label _lblTotalAmount;
        private DataGridView _dgvRentals;

        private List<Customer> _boundCustomers = new List<Customer>();
        private List<Vehicle> _boundVehicles = new List<Vehicle>();

        public RentalCreationControl(RentalManager manager)
        {
            _manager = manager;
            Dock = DockStyle.Fill;
            BackColor = UiTheme.ContentBg;

            BuildUi();
            _manager.DataChanged += (s, e) => RefreshData();
            RefreshData();
        }

        private void BuildUi()
        {
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = UiTheme.HeaderBg,
                Padding = new Padding(22, 14, 22, 10)
            };
            Label lblTitle = new Label
            {
                Text = "🔑  Araç Kiralama — Yeni Kiralama Sözleşmesi ve Polimorfik Ücret Hesaplama",
                Font = UiTheme.TitleFont,
                ForeColor = UiTheme.TextLight,
                AutoSize = true,
                Location = new Point(22, 14)
            };
            headerPanel.Controls.Add(lblTitle);

            Panel bodyPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // Üst Kiralama Formu
            Panel formCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(18)
            };
            UiTheme.AttachCardBorder(formCard, UiTheme.PrimaryBlue);

            Label lblFormHeader = new Label
            {
                Text = "Kiralama Kaydı Oluşturma (Yalnızca 'Müsait' durumdaki araçlar listelenir)",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(16, 12),
                AutoSize = true
            };
            formCard.Controls.Add(lblFormHeader);

            // Müşteri Seçimi
            AddFieldLabel(formCard, "Müşteri Seçiniz:", 16, 44);
            _cmbCustomer = new ComboBox
            {
                Location = new Point(16, 66),
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            UiTheme.StyleInputControl(_cmbCustomer);
            formCard.Controls.Add(_cmbCustomer);

            // Müsait Araç Seçimi
            AddFieldLabel(formCard, "Müsait Araç Seçiniz:", 376, 44);
            _cmbAvailableVehicle = new ComboBox
            {
                Location = new Point(376, 66),
                Width = 420,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            UiTheme.StyleInputControl(_cmbAvailableVehicle);
            _cmbAvailableVehicle.SelectedIndexChanged += (s, e) => UpdatePricePreview();
            formCard.Controls.Add(_cmbAvailableVehicle);

            // Başlangıç ve Bitiş Tarihleri
            AddFieldLabel(formCard, "Başlangıç Tarihi:", 16, 102);
            _dtpStart = new DateTimePicker
            {
                Location = new Point(16, 124),
                Width = 160,
                Font = UiTheme.InputFont,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            _dtpStart.ValueChanged += (s, e) => UpdatePricePreview();
            formCard.Controls.Add(_dtpStart);

            AddFieldLabel(formCard, "Bitiş Tarihi:", 196, 102);
            _dtpEnd = new DateTimePicker
            {
                Location = new Point(196, 124),
                Width = 160,
                Font = UiTheme.InputFont,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(3)
            };
            _dtpEnd.ValueChanged += (s, e) => UpdatePricePreview();
            formCard.Controls.Add(_dtpEnd);

            // Ücret Önizleme Kutusu
            Panel priceBox = new Panel
            {
                Location = new Point(376, 102),
                Size = new Size(420, 82),
                BackColor = Color.FromArgb(24, 34, 54),
                BorderStyle = BorderStyle.FixedSingle
            };

            _lblDaysCount = new Label
            {
                Text = "Kiralama Süresi: 3 Gün",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = UiTheme.TextLight,
                Location = new Point(12, 8),
                AutoSize = true
            };
            priceBox.Controls.Add(_lblDaysCount);

            _lblPricingFormula = new Label
            {
                Text = "Polimorfik Tarife: Araç seçiniz...",
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
                ForeColor = UiTheme.NeutralGray,
                Location = new Point(12, 30),
                AutoSize = true
            };
            priceBox.Controls.Add(_lblPricingFormula);

            _lblTotalAmount = new Label
            {
                Text = "TOPLAM ÜCRET: 0,00 ₺",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(12, 52),
                AutoSize = true
            };
            priceBox.Controls.Add(_lblTotalAmount);
            formCard.Controls.Add(priceBox);

            // Kiralama Onay Butonu
            Button btnConfirmRental = UiTheme.CreateActionButton("✅ Kiralamayı Onayla ve Kaydet", UiTheme.SuccessGreen, 240, 36);
            btnConfirmRental.Location = new Point(16, 156);
            btnConfirmRental.Click += BtnConfirmRental_Click;
            formCard.Controls.Add(btnConfirmRental);

            // Alt Kiralama Geçmişi Tablosu
            Panel gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(16)
            };
            UiTheme.AttachCardBorder(gridCard, UiTheme.SuccessGreen);

            Label lblGridTitle = new Label
            {
                Text = "📋  Tüm Kiralama Kayıtları (Aktif ve Tamamlanan Kiralamalar)",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.PrimaryBlue,
                Dock = DockStyle.Top,
                Height = 30
            };

            _dgvRentals = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleDataGridView(_dgvRentals);
            _dgvRentals.Columns.Add("Id", "No");
            _dgvRentals.Columns["Id"].FillWeight = 35;
            _dgvRentals.Columns.Add("Customer", "Müşteri Ad Soyad");
            _dgvRentals.Columns["Customer"].FillWeight = 90;
            _dgvRentals.Columns.Add("Plate", "Araç Plaka");
            _dgvRentals.Columns["Plate"].FillWeight = 68;
            _dgvRentals.Columns.Add("Vehicle", "Marka / Model / Kategori");
            _dgvRentals.Columns["Vehicle"].FillWeight = 115;
            _dgvRentals.Columns.Add("StartDate", "Başlangıç");
            _dgvRentals.Columns["StartDate"].FillWeight = 62;
            _dgvRentals.Columns.Add("EndDate", "Bitiş");
            _dgvRentals.Columns["EndDate"].FillWeight = 62;
            _dgvRentals.Columns.Add("Days", "Süre");
            _dgvRentals.Columns["Days"].FillWeight = 48;
            _dgvRentals.Columns.Add("TotalPrice", "Toplam Ücret");
            _dgvRentals.Columns["TotalPrice"].FillWeight = 75;
            _dgvRentals.Columns.Add("Status", "Durum");
            _dgvRentals.Columns["Status"].FillWeight = 85;

            gridCard.Controls.Add(_dgvRentals);
            gridCard.Controls.Add(lblGridTitle);

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = Color.Transparent };

            bodyPanel.Controls.Add(gridCard);
            bodyPanel.Controls.Add(spacer);
            bodyPanel.Controls.Add(formCard);

            Controls.Add(bodyPanel);
            Controls.Add(headerPanel);
        }

        private Label AddFieldLabel(Control parent, string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Location = new Point(x, y),
                AutoSize = true
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private void UpdatePricePreview()
        {
            if (_cmbAvailableVehicle.SelectedIndex < 0 || _cmbAvailableVehicle.SelectedIndex >= _boundVehicles.Count)
            {
                _lblDaysCount.Text = "Kiralama Süresi: -";
                _lblPricingFormula.Text = "Müsait araç bulunamadı veya seçilmedi.";
                _lblTotalAmount.Text = "TOPLAM ÜCRET: 0,00 ₺";
                return;
            }

            DateTime start = _dtpStart.Value.Date;
            DateTime end = _dtpEnd.Value.Date;

            if (end < start)
            {
                _lblDaysCount.Text = "⚠️ HATA: Bitiş tarihi başlangıç tarihinden önce olamaz!";
                _lblDaysCount.ForeColor = UiTheme.DangerRed;
                _lblPricingFormula.Text = "Lütfen geçerli bir tarih aralığı seçiniz.";
                _lblTotalAmount.Text = "TOPLAM ÜCRET: GEÇERSİZ TARİH";
                _lblTotalAmount.ForeColor = UiTheme.DangerRed;
                return;
            }

            int days = (end - start).Days;
            if (days == 0) days = 1;

            Vehicle selectedVehicle = _boundVehicles[_cmbAvailableVehicle.SelectedIndex];
            decimal total = selectedVehicle.CalculateRentalPrice(days);

            _lblDaysCount.Text = string.Format("Kiralama Süresi: {0} Gün ({1:dd.MM.yyyy} - {2:dd.MM.yyyy})", days, start, end);
            _lblDaysCount.ForeColor = UiTheme.TextDark;
            _lblPricingFormula.Text = selectedVehicle.GetPricingBreakdown(days);
            _lblTotalAmount.Text = string.Format("TOPLAM ÜCRET: {0:N2} ₺", total);
            _lblTotalAmount.ForeColor = UiTheme.PrimaryBlue;
        }

        private void BtnConfirmRental_Click(object sender, EventArgs e)
        {
            try
            {
                if (_cmbCustomer.SelectedIndex < 0 || _cmbCustomer.SelectedIndex >= _boundCustomers.Count)
                    throw new InvalidOperationException("Lütfen kiralama yapılacak müşteriyi seçiniz!");

                if (_cmbAvailableVehicle.SelectedIndex < 0 || _cmbAvailableVehicle.SelectedIndex >= _boundVehicles.Count)
                    throw new InvalidOperationException("Şu anda seçili veya müsait bir araç bulunmamaktadır!");

                Customer selectedCustomer = _boundCustomers[_cmbCustomer.SelectedIndex];
                Vehicle selectedVehicle = _boundVehicles[_cmbAvailableVehicle.SelectedIndex];

                Rental created = _manager.CreateRental(
                    selectedCustomer.Id,
                    selectedVehicle.Id,
                    _dtpStart.Value.Date,
                    _dtpEnd.Value.Date
                );

                MessageBox.Show(
                    string.Format(
                        "Kiralama kaydı başarıyla oluşturuldu!\n\n" +
                        "• Kiralama No : #{0}\n" +
                        "• Müşteri     : {1}\n" +
                        "• Araç        : {2} ({3} {4})\n" +
                        "• Süre        : {5} Gün\n" +
                        "• Toplam Ücret: {6:N2} ₺\n" +
                        "• Araç Durumu : Kirada olarak güncellendi.",
                        created.Id,
                        created.Customer.FullName,
                        created.Vehicle.PlateNumber,
                        created.Vehicle.Brand,
                        created.Vehicle.Model,
                        created.TotalDays,
                        created.TotalPrice
                    ),
                    "Kiralama Onaylandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kiralama İşlemi Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void RefreshData()
        {
            _boundCustomers = _manager.GetAllCustomers();
            _cmbCustomer.Items.Clear();
            foreach (Customer c in _boundCustomers)
            {
                _cmbCustomer.Items.Add(c.ToString());
            }
            if (_cmbCustomer.Items.Count > 0)
                _cmbCustomer.SelectedIndex = 0;

            _boundVehicles = _manager.GetAvailableVehicles();
            _cmbAvailableVehicle.Items.Clear();
            foreach (Vehicle v in _boundVehicles)
            {
                _cmbAvailableVehicle.Items.Add(v.ToString());
            }
            if (_cmbAvailableVehicle.Items.Count > 0)
                _cmbAvailableVehicle.SelectedIndex = 0;

            UpdatePricePreview();

            _dgvRentals.Rows.Clear();
            foreach (Rental r in _manager.GetAllRentals())
            {
                int idx = _dgvRentals.Rows.Add(
                    r.Id,
                    r.Customer.FullName,
                    r.Vehicle.PlateNumber,
                    string.Format("{0} {1} ({2})", r.Vehicle.Brand, r.Vehicle.Model, r.Vehicle.VehicleType),
                    r.StartDate.ToString("dd.MM.yyyy"),
                    r.EndDate.ToString("dd.MM.yyyy"),
                    r.TotalDays + " Gün",
                    string.Format("{0:N2} ₺", r.TotalPrice),
                    r.StatusText
                );

                if (r.Status == RentalStatus.Aktif)
                    _dgvRentals.Rows[idx].Cells["Status"].Style.ForeColor = UiTheme.WarningAmber;
                else
                    _dgvRentals.Rows[idx].Cells["Status"].Style.ForeColor = UiTheme.SuccessGreen;
            }
        }
    }
}
