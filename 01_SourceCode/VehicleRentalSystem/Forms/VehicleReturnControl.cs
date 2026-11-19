using System;
using System.Drawing;
using System.Windows.Forms;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms
{
    /// <summary>
    /// MODÜL 5: ARAÇ İADE
    /// Aktif kiralamaların listelenmesi, seçilen kiralamanın iade alınması,
    /// kiralama durumunun 'Tamamlandı' ve aracın durumunun yeniden 'Müsait' yapılmasını sağlar.
    /// </summary>
    public class VehicleReturnControl : UserControl
    {
        private readonly RentalManager _manager;

        private DataGridView _dgvActiveRentals;
        private DataGridView _dgvCompletedRentals;
        private Label _lblSelectedRentalInfo;
        private int _selectedRentalId = -1;

        public VehicleReturnControl(RentalManager manager)
        {
            _manager = manager;
            Dock = DockStyle.Fill;
            BackColor = UiTheme.ContentBg;

            BuildUi();
            _manager.DataChanged += (s, e) => RefreshGrids();
            RefreshGrids();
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
                Text = "Araç İade — Aktif Kiralama Sonlandırma ve Filoya Teslim Alma",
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

            // Üst İşlem Çubuğu
            Panel actionCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(18)
            };
            UiTheme.AttachCardBorder(actionCard, UiTheme.PrimaryBlue);

            _lblSelectedRentalInfo = new Label
            {
                Text = "İade Alınacak Sözleşme: Lütfen aşağıdaki aktif kiralamalar tablosundan bir kayıt seçiniz.",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = UiTheme.TextLight,
                Location = new Point(16, 28),
                AutoSize = true
            };
            actionCard.Controls.Add(_lblSelectedRentalInfo);

            Button btnCompleteReturn = UiTheme.CreateActionButton("✓ Seçili Aracı İade Al (Teslim Al)", UiTheme.SuccessGreen, 265, 40);
            btnCompleteReturn.Click += BtnCompleteReturn_Click;
            actionCard.Controls.Add(btnCompleteReturn);

            actionCard.Resize += (s, e) =>
            {
                btnCompleteReturn.Location = new Point(actionCard.Width - btnCompleteReturn.Width - 18, 21);
            };

            // Orta Tablo: Aktif Kiralamalar
            Panel activeCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 240,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(16)
            };
            UiTheme.AttachCardBorder(activeCard, UiTheme.WarningAmber);

            Label lblActiveTitle = new Label
            {
                Text = "Şu Anda Aktif Olan (Kiradaki) Araçlar — İade için bir satıra tıklayınız",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.WarningAmber,
                Dock = DockStyle.Top,
                Height = 30
            };

            _dgvActiveRentals = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleDataGridView(_dgvActiveRentals);
            _dgvActiveRentals.Columns.Add("Id", "No");
            _dgvActiveRentals.Columns["Id"].FillWeight = 36;
            _dgvActiveRentals.Columns.Add("Customer", "Müşteri");
            _dgvActiveRentals.Columns["Customer"].FillWeight = 95;
            _dgvActiveRentals.Columns.Add("Plate", "Plaka");
            _dgvActiveRentals.Columns["Plate"].FillWeight = 78;
            _dgvActiveRentals.Columns.Add("Vehicle", "Araç");
            _dgvActiveRentals.Columns["Vehicle"].FillWeight = 128;
            _dgvActiveRentals.Columns.Add("StartDate", "Başlangıç");
            _dgvActiveRentals.Columns["StartDate"].FillWeight = 72;
            _dgvActiveRentals.Columns.Add("EndDate", "Bitiş");
            _dgvActiveRentals.Columns["EndDate"].FillWeight = 72;
            _dgvActiveRentals.Columns.Add("Days", "Süre");
            _dgvActiveRentals.Columns["Days"].FillWeight = 50;
            _dgvActiveRentals.Columns.Add("TotalPrice", "Toplam Ücret");
            _dgvActiveRentals.Columns["TotalPrice"].FillWeight = 85;
            _dgvActiveRentals.Columns.Add("Status", "Durum");
            _dgvActiveRentals.Columns["Status"].FillWeight = 95;

            _dgvActiveRentals.SelectionChanged += DgvActiveRentals_SelectionChanged;

            activeCard.Controls.Add(_dgvActiveRentals);
            activeCard.Controls.Add(lblActiveTitle);

            // Alt Tablo: Tamamlanmış (İade Edilmiş) Kiralamalar
            Panel completedCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(16)
            };
            UiTheme.AttachCardBorder(completedCard, UiTheme.SuccessGreen);

            Label lblCompletedTitle = new Label
            {
                Text = "Tamamlanan (İade Alınmış) Kiralamalar Geçmişi",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.SuccessGreen,
                Dock = DockStyle.Top,
                Height = 30
            };

            _dgvCompletedRentals = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleDataGridView(_dgvCompletedRentals);
            _dgvCompletedRentals.Columns.Add("Id", "No");
            _dgvCompletedRentals.Columns["Id"].FillWeight = 38;
            _dgvCompletedRentals.Columns.Add("Customer", "Müşteri");
            _dgvCompletedRentals.Columns["Customer"].FillWeight = 100;
            _dgvCompletedRentals.Columns.Add("Plate", "Plaka");
            _dgvCompletedRentals.Columns["Plate"].FillWeight = 80;
            _dgvCompletedRentals.Columns.Add("Vehicle", "Araç Marka / Model");
            _dgvCompletedRentals.Columns["Vehicle"].FillWeight = 135;
            _dgvCompletedRentals.Columns.Add("Days", "Süre");
            _dgvCompletedRentals.Columns["Days"].FillWeight = 52;
            _dgvCompletedRentals.Columns.Add("TotalPrice", "Toplam Ücret");
            _dgvCompletedRentals.Columns["TotalPrice"].FillWeight = 88;
            _dgvCompletedRentals.Columns.Add("ReturnTime", "İade Durumu");
            _dgvCompletedRentals.Columns["ReturnTime"].FillWeight = 120;

            completedCard.Controls.Add(_dgvCompletedRentals);
            completedCard.Controls.Add(lblCompletedTitle);

            Panel spacer1 = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Panel spacer2 = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };

            bodyPanel.Controls.Add(completedCard);
            bodyPanel.Controls.Add(spacer2);
            bodyPanel.Controls.Add(activeCard);
            bodyPanel.Controls.Add(spacer1);
            bodyPanel.Controls.Add(actionCard);

            Controls.Add(bodyPanel);
            Controls.Add(headerPanel);
        }

        private void DgvActiveRentals_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvActiveRentals.SelectedRows.Count == 0)
            {
                _selectedRentalId = -1;
                _lblSelectedRentalInfo.Text = "İade Alınacak Sözleşme: Lütfen aşağıdaki aktif kiralamalar tablosundan bir kayıt seçiniz.";
                _lblSelectedRentalInfo.ForeColor = UiTheme.TextDark;
                return;
            }

            object val = _dgvActiveRentals.SelectedRows[0].Cells["Id"].Value;
            if (val == null) return;

            int id;
            if (int.TryParse(val.ToString(), out id))
            {
                _selectedRentalId = id;
                string plate = _dgvActiveRentals.SelectedRows[0].Cells["Plate"].Value.ToString();
                string cust = _dgvActiveRentals.SelectedRows[0].Cells["Customer"].Value.ToString();
                _lblSelectedRentalInfo.Text = string.Format("Seçili Aktif Kiralama: #{0} — Plaka: {1} (Müşteri: {2})", id, plate, cust);
                _lblSelectedRentalInfo.ForeColor = UiTheme.PrimaryBlue;
            }
        }

        private void BtnCompleteReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedRentalId <= 0)
                    throw new InvalidOperationException("Lütfen önce 'Şu Anda Aktif Olan Kiralamalar' tablosundan iade alınacak kaydı seçiniz!");

                Rental returned = _manager.ReturnVehicle(_selectedRentalId);

                MessageBox.Show(
                    string.Format(
                        "Araç iade işlemi başarıyla tamamlandı!\n\n" +
                        "• Sözleşme No    : #{0}\n" +
                        "• Teslim Eden    : {1}\n" +
                        "• İade Edilen Araç: {2} ({3} {4})\n" +
                        "• Kiralama Durumu: Tamamlandı\n" +
                        "• Araç Durumu    : Yeniden 'Müsait' olarak güncellendi.",
                        returned.Id,
                        returned.Customer.FullName,
                        returned.Vehicle.PlateNumber,
                        returned.Vehicle.Brand,
                        returned.Vehicle.Model
                    ),
                    "İade İşlemi Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İade Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void RefreshGrids()
        {
            _dgvActiveRentals.SelectionChanged -= DgvActiveRentals_SelectionChanged;
            _dgvActiveRentals.Rows.Clear();

            foreach (Rental r in _manager.GetActiveRentals())
            {
                int idx = _dgvActiveRentals.Rows.Add(
                    r.Id,
                    r.Customer.FullName,
                    r.Vehicle.PlateNumber,
                    string.Format("{0} {1}", r.Vehicle.Brand, r.Vehicle.Model),
                    r.StartDate.ToString("dd.MM.yyyy"),
                    r.EndDate.ToString("dd.MM.yyyy"),
                    r.TotalDays + " Gün",
                    string.Format("{0:N2} ₺", r.TotalPrice),
                    r.StatusText
                );
                _dgvActiveRentals.Rows[idx].Cells["Status"].Style.ForeColor = UiTheme.WarningAmber;
            }

            _dgvActiveRentals.SelectionChanged += DgvActiveRentals_SelectionChanged;
            if (_dgvActiveRentals.Rows.Count > 0)
            {
                _dgvActiveRentals.Rows[0].Selected = true;
                DgvActiveRentals_SelectionChanged(this, EventArgs.Empty);
            }
            else
            {
                _selectedRentalId = -1;
                _lblSelectedRentalInfo.Text = "Şu anda aktif kiralama bulunmamaktadır. Tüm araçlar müsaittir.";
                _lblSelectedRentalInfo.ForeColor = UiTheme.SuccessGreen;
            }

            _dgvCompletedRentals.Rows.Clear();
            foreach (Rental r in _manager.GetAllRentals())
            {
                if (r.Status == RentalStatus.Tamamlandi)
                {
                    string retInfo = r.ActualReturnDate.HasValue
                        ? string.Format("İade: {0:dd.MM.yyyy HH:mm}", r.ActualReturnDate.Value)
                        : "Tamamlandı";

                    int idx = _dgvCompletedRentals.Rows.Add(
                        r.Id,
                        r.Customer.FullName,
                        r.Vehicle.PlateNumber,
                        string.Format("{0} {1}", r.Vehicle.Brand, r.Vehicle.Model),
                        r.TotalDays + " Gün",
                        string.Format("{0:N2} ₺", r.TotalPrice),
                        retInfo
                    );
                    _dgvCompletedRentals.Rows[idx].Cells["ReturnTime"].Style.ForeColor = UiTheme.SuccessGreen;
                }
            }
        }
    }
}
