using System;
using System.Drawing;
using System.Windows.Forms;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms
{
    /// <summary>
    /// MODÜL 2: ARAÇ YÖNETİMİ
    /// Araç ekleme, listeleme, seçilen aracın bilgilerini güncelleme ve silme işlemlerini yürütür.
    /// Marka ve Model alanlarında otomatik tamamlama (AutoComplete) ve VehicleCatalog doğrulaması sunar.
    /// </summary>
    public class VehicleManagementControl : UserControl
    {
        private readonly RentalManager _manager;

        private ComboBox _cmbCategory;
        private TextBox _txtPlate;
        private ComboBox _cmbBrand;
        private ComboBox _cmbModel;
        private TextBox _txtYear;
        private TextBox _txtDailyRate;

        // Alt sınıflara özgü dinamik kontroller
        private Label _lblDynamic1;
        private TextBox _txtDynamicNumeric;
        private Label _lblDynamic2;
        private ComboBox _cmbTransmission;
        private CheckBox _chkFourWheelDrive;

        private DataGridView _dgvVehicles;
        private int _selectedVehicleId = -1;
        private Label _lblSelectedInfo;

        public VehicleManagementControl(RentalManager manager)
        {
            _manager = manager;
            Dock = DockStyle.Fill;
            BackColor = UiTheme.ContentBg;

            BuildUi();
            _manager.DataChanged += (s, e) => RefreshGrid();
            RefreshGrid();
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
                Text = "🚗  Araç Yönetimi — Akıllı Marka/Model Katalogu, Filo Kayıt ve Güncelleme",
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

            // Üst Form Kartı
            Panel formCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 205,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(18)
            };
            UiTheme.AttachCardBorder(formCard, UiTheme.PrimaryBlue);

            Label lblFormHeader = new Label
            {
                Text = "Araç Bilgileri Formu (Marka/Model Otomatik Tamamlama ve Katalog Doğrulamalı)",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(16, 12),
                AutoSize = true
            };
            formCard.Controls.Add(lblFormHeader);

            _lblSelectedInfo = new Label
            {
                Text = "Seçili Kayıt: Yok (Yeni Kayıt Modu)",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = UiTheme.NeutralGray,
                Location = new Point(660, 14),
                AutoSize = true
            };
            formCard.Controls.Add(_lblSelectedInfo);

            // Satır 1: Kategori, Plaka, Marka (AutoComplete ComboBox), Model (AutoComplete ComboBox)
            AddFieldLabel(formCard, "Araç Kategorisi:", 16, 44);
            _cmbCategory = new ComboBox
            {
                Location = new Point(16, 66),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            UiTheme.StyleInputControl(_cmbCategory);
            _cmbCategory.Items.AddRange(new object[] { "Otomobil", "SUV / Arazi", "Ticari Araç" });
            _cmbCategory.SelectedIndex = 0;
            _cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;
            formCard.Controls.Add(_cmbCategory);

            AddFieldLabel(formCard, "Plaka (Örn: 34 ABC 123):", 196, 44);
            _txtPlate = new TextBox { Location = new Point(196, 66), Width = 160 };
            UiTheme.StyleInputControl(_txtPlate);
            formCard.Controls.Add(_txtPlate);

            AddFieldLabel(formCard, "Marka (Yazın: 'ci' -> Citroen):", 376, 44);
            _cmbBrand = new ComboBox
            {
                Location = new Point(376, 66),
                Width = 185,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems
            };
            UiTheme.StyleInputControl(_cmbBrand);
            _cmbBrand.Items.AddRange(VehicleCatalog.GetAllBrands());
            _cmbBrand.SelectedIndexChanged += (s, e) => PopulateModelsForCurrentBrand();
            _cmbBrand.TextUpdate += (s, e) => PopulateModelsForCurrentBrand();
            formCard.Controls.Add(_cmbBrand);

            AddFieldLabel(formCard, "Model (Markaya Göre Otomatik):", 581, 44);
            _cmbModel = new ComboBox
            {
                Location = new Point(581, 66),
                Width = 185,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems
            };
            UiTheme.StyleInputControl(_cmbModel);
            formCard.Controls.Add(_cmbModel);

            // Başlangıçta ilk markayı seç ve modellerini doldur
            if (_cmbBrand.Items.Count > 0)
            {
                _cmbBrand.SelectedItem = "Citroen";
                PopulateModelsForCurrentBrand();
            }

            // Satır 2: Üretim Yılı, Günlük Ücret, Alt Sınıfa Özgü Dinamik Alanlar
            AddFieldLabel(formCard, "Üretim Yılı (1990-2027):", 16, 102);
            _txtYear = new TextBox { Location = new Point(16, 124), Width = 160, Text = "2024" };
            UiTheme.StyleInputControl(_txtYear);
            formCard.Controls.Add(_txtYear);

            AddFieldLabel(formCard, "Günlük Kira Ücreti (₺):", 196, 102);
            _txtDailyRate = new TextBox { Location = new Point(196, 124), Width = 160, Text = "1550" };
            UiTheme.StyleInputControl(_txtDailyRate);
            formCard.Controls.Add(_txtDailyRate);

            _lblDynamic1 = AddFieldLabel(formCard, "Kapı Sayısı (2-5):", 376, 102);
            _txtDynamicNumeric = new TextBox { Location = new Point(376, 124), Width = 185, Text = "4" };
            UiTheme.StyleInputControl(_txtDynamicNumeric);
            formCard.Controls.Add(_txtDynamicNumeric);

            _lblDynamic2 = AddFieldLabel(formCard, "Vites Tipi:", 581, 102);
            _cmbTransmission = new ComboBox
            {
                Location = new Point(581, 124),
                Width = 185,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            UiTheme.StyleInputControl(_cmbTransmission);
            _cmbTransmission.Items.AddRange(new object[] { "Otomatik", "Manuel" });
            _cmbTransmission.SelectedIndex = 0;
            formCard.Controls.Add(_cmbTransmission);

            _chkFourWheelDrive = new CheckBox
            {
                Text = "4x4 Arazi Çekiş Sistemi (+%10 Arazi Güvencesi)",
                Location = new Point(376, 124),
                AutoSize = true,
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextLight,
                Checked = true,
                Visible = false
            };
            formCard.Controls.Add(_chkFourWheelDrive);

            // Butonlar (Ekle, Güncelle, Sil, Temizle)
            Button btnAdd = UiTheme.CreateActionButton("➕ Araç Ekle", UiTheme.SuccessGreen, 135, 36);
            btnAdd.Location = new Point(16, 160);
            btnAdd.Click += BtnAdd_Click;
            formCard.Controls.Add(btnAdd);

            Button btnUpdate = UiTheme.CreateActionButton("✏️ Güncelle", UiTheme.ActionBlue, 135, 36);
            btnUpdate.Location = new Point(162, 160);
            btnUpdate.Click += BtnUpdate_Click;
            formCard.Controls.Add(btnUpdate);

            Button btnDelete = UiTheme.CreateActionButton("🗑️ Aracı Sil", UiTheme.DangerRed, 135, 36);
            btnDelete.Location = new Point(308, 160);
            btnDelete.Click += BtnDelete_Click;
            formCard.Controls.Add(btnDelete);

            Button btnClear = UiTheme.CreateActionButton("🔄 Formu Temizle", Color.FromArgb(71, 85, 105), 145, 36);
            btnClear.Location = new Point(454, 160);
            btnClear.Click += (s, e) => ClearForm();
            formCard.Controls.Add(btnClear);

            // Alt Liste Kartı
            Panel gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(16),
                Margin = new Padding(0, 14, 0, 0)
            };
            UiTheme.AttachCardBorder(gridCard, UiTheme.SuccessGreen);

            Label lblGridTitle = new Label
            {
                Text = "📋  Kayıtlı Araç Listesi (Düzenlemek veya silmek için tablodan bir araca tıklayınız)",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.PrimaryBlue,
                Dock = DockStyle.Top,
                Height = 30
            };

            _dgvVehicles = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleDataGridView(_dgvVehicles);
            _dgvVehicles.Columns.Add("Id", "ID");
            _dgvVehicles.Columns["Id"].FillWeight = 34;
            _dgvVehicles.Columns.Add("Plate", "Plaka");
            _dgvVehicles.Columns["Plate"].FillWeight = 76;
            _dgvVehicles.Columns.Add("Category", "Kategori (Sınıf)");
            _dgvVehicles.Columns["Category"].FillWeight = 85;
            _dgvVehicles.Columns.Add("Brand", "Marka");
            _dgvVehicles.Columns["Brand"].FillWeight = 68;
            _dgvVehicles.Columns.Add("Model", "Model");
            _dgvVehicles.Columns["Model"].FillWeight = 76;
            _dgvVehicles.Columns.Add("Year", "Yıl");
            _dgvVehicles.Columns["Year"].FillWeight = 48;
            _dgvVehicles.Columns.Add("Rate", "Ücret/Gün");
            _dgvVehicles.Columns["Rate"].FillWeight = 76;
            _dgvVehicles.Columns.Add("Detail", "Teknik Özellik");
            _dgvVehicles.Columns["Detail"].FillWeight = 135;
            _dgvVehicles.Columns.Add("Status", "Durum");
            _dgvVehicles.Columns["Status"].FillWeight = 74;

            _dgvVehicles.SelectionChanged += DgvVehicles_SelectionChanged;

            gridCard.Controls.Add(_dgvVehicles);
            gridCard.Controls.Add(lblGridTitle);

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = Color.Transparent };

            bodyPanel.Controls.Add(gridCard);
            bodyPanel.Controls.Add(spacer);
            bodyPanel.Controls.Add(formCard);

            Controls.Add(bodyPanel);
            Controls.Add(headerPanel);
        }

        private void PopulateModelsForCurrentBrand()
        {
            string currentBrand = _cmbBrand.Text.Trim();
            string[] models = VehicleCatalog.GetModelsForBrand(currentBrand);

            string previousModel = _cmbModel.Text;
            _cmbModel.Items.Clear();
            if (models.Length > 0)
            {
                _cmbModel.Items.AddRange(models);
                if (!string.IsNullOrEmpty(previousModel) && _cmbModel.Items.Contains(previousModel))
                    _cmbModel.SelectedItem = previousModel;
                else
                    _cmbModel.SelectedIndex = 0;
            }
        }

        private Label AddFieldLabel(Control parent, string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextLight,
                Location = new Point(x, y),
                AutoSize = true
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string cat = _cmbCategory.SelectedItem != null ? _cmbCategory.SelectedItem.ToString() : "Otomobil";
            if (cat == "Otomobil")
            {
                _lblDynamic1.Visible = true;
                _lblDynamic1.Text = "Kapı Sayısı (2-5):";
                _txtDynamicNumeric.Visible = true;
                if (_selectedVehicleId == -1) _txtDynamicNumeric.Text = "4";

                _lblDynamic2.Visible = true;
                _cmbTransmission.Visible = true;
                _chkFourWheelDrive.Visible = false;
            }
            else if (cat == "SUV / Arazi")
            {
                _lblDynamic1.Visible = false;
                _txtDynamicNumeric.Visible = false;
                _lblDynamic2.Visible = false;
                _cmbTransmission.Visible = false;
                _chkFourWheelDrive.Visible = true;
            }
            else if (cat == "Ticari Araç")
            {
                _lblDynamic1.Visible = true;
                _lblDynamic1.Text = "Yük Kapasitesi (Kg):";
                _txtDynamicNumeric.Visible = true;
                if (_selectedVehicleId == -1) _txtDynamicNumeric.Text = "1500";

                _lblDynamic2.Visible = false;
                _cmbTransmission.Visible = false;
                _chkFourWheelDrive.Visible = false;
            }
        }

        private void ParseNumericInputs(out int year, out decimal dailyRate, out int extraNumeric)
        {
            if (!int.TryParse(_txtYear.Text.Trim(), out year))
                throw new ArgumentException("Üretim yılı alanına yalnızca geçerli bir tam sayı girilmelidir (Örn: 2024)!");

            string normalizedRate = _txtDailyRate.Text.Trim().Replace(".", ",");
            if (!decimal.TryParse(normalizedRate, out dailyRate))
                throw new ArgumentException("Günlük kira ücreti alanına geçerli bir sayısal tutar girilmelidir (Örn: 1550)!");

            extraNumeric = 4;
            if (_txtDynamicNumeric.Visible)
            {
                if (!int.TryParse(_txtDynamicNumeric.Text.Trim(), out extraNumeric))
                    throw new ArgumentException(string.Format("'{0}' alanına geçerli bir tam sayı girilmelidir!", _lblDynamic1.Text.Replace(":", "")));
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int year;
                decimal dailyRate;
                int extraNumeric;
                ParseNumericInputs(out year, out dailyRate, out extraNumeric);

                string category = _cmbCategory.SelectedItem != null ? _cmbCategory.SelectedItem.ToString() : "";
                string transmission = _cmbTransmission.SelectedItem != null ? _cmbTransmission.SelectedItem.ToString() : "Otomatik";

                Vehicle added = _manager.AddVehicle(
                    category,
                    _txtPlate.Text,
                    _cmbBrand.Text,
                    _cmbModel.Text,
                    year,
                    dailyRate,
                    extraNumeric,
                    transmission,
                    _chkFourWheelDrive.Checked
                );

                MessageBox.Show(
                    string.Format("'{0}' plakalı {1} {2} ({3}) başarıyla filoya eklendi!", added.PlateNumber, added.Brand, added.Model, added.VehicleType),
                    "Araç Kaydı Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama / Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedVehicleId <= 0)
                    throw new InvalidOperationException("Lütfen önce aşağıdaki tablodan güncellenecek bir araç seçiniz!");

                int year;
                decimal dailyRate;
                int extraNumeric;
                ParseNumericInputs(out year, out dailyRate, out extraNumeric);

                string transmission = _cmbTransmission.SelectedItem != null ? _cmbTransmission.SelectedItem.ToString() : "Otomatik";

                _manager.UpdateVehicle(
                    _selectedVehicleId,
                    _txtPlate.Text,
                    _cmbBrand.Text,
                    _cmbModel.Text,
                    year,
                    dailyRate,
                    extraNumeric,
                    transmission,
                    _chkFourWheelDrive.Checked
                );

                MessageBox.Show("Seçili aracın bilgileri başarıyla güncellendi!", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedVehicleId <= 0)
                    throw new InvalidOperationException("Lütfen önce aşağıdaki tablodan silinecek bir araç seçiniz!");

                Vehicle v = _manager.GetVehicleById(_selectedVehicleId);
                if (v == null)
                    throw new InvalidOperationException("Seçili araç bulunamadı!");

                DialogResult confirm = MessageBox.Show(
                    string.Format("'{0}' plakalı {1} {2} aracını silmek istediğinize emin misiniz?", v.PlateNumber, v.Brand, v.Model),
                    "Araç Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    _manager.DeleteVehicle(_selectedVehicleId);
                    MessageBox.Show("Araç kaydı başarıyla silindi.", "Silme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Araç Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvVehicles_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvVehicles.SelectedRows.Count == 0)
                return;

            object val = _dgvVehicles.SelectedRows[0].Cells["Id"].Value;
            if (val == null) return;

            int id;
            if (int.TryParse(val.ToString(), out id))
            {
                Vehicle v = _manager.GetVehicleById(id);
                if (v != null)
                {
                    _selectedVehicleId = v.Id;
                    _cmbCategory.SelectedItem = v.VehicleType;
                    _cmbCategory.Enabled = false;
                    _txtPlate.Text = v.PlateNumber;
                    _cmbBrand.Text = v.Brand;
                    PopulateModelsForCurrentBrand();
                    _cmbModel.Text = v.Model;
                    _txtYear.Text = v.Year.ToString();
                    _txtDailyRate.Text = v.DailyRate.ToString("0.##");

                    if (v is Car)
                    {
                        Car c = (Car)v;
                        _txtDynamicNumeric.Text = c.DoorCount.ToString();
                        _cmbTransmission.SelectedItem = c.TransmissionType;
                    }
                    else if (v is Suv)
                    {
                        Suv s = (Suv)v;
                        _chkFourWheelDrive.Checked = s.IsFourWheelDrive;
                    }
                    else if (v is CommercialVehicle)
                    {
                        CommercialVehicle cv = (CommercialVehicle)v;
                        _txtDynamicNumeric.Text = cv.LoadCapacityKg.ToString();
                    }

                    _lblSelectedInfo.Text = string.Format("Seçili Araç: #{0} - {1} ({2})", v.Id, v.PlateNumber, v.StatusText);
                    _lblSelectedInfo.ForeColor = UiTheme.PrimaryBlue;
                }
            }
        }

        public void ClearForm()
        {
            _selectedVehicleId = -1;
            _cmbCategory.Enabled = true;
            _cmbCategory.SelectedIndex = 0;
            _txtPlate.Clear();
            _cmbBrand.SelectedItem = "Citroen";
            PopulateModelsForCurrentBrand();
            _txtYear.Text = "2024";
            _txtDailyRate.Text = "1550";
            _txtDynamicNumeric.Text = "4";
            _cmbTransmission.SelectedIndex = 0;
            _chkFourWheelDrive.Checked = true;
            _dgvVehicles.ClearSelection();
            _lblSelectedInfo.Text = "Seçili Kayıt: Yok (Yeni Kayıt Modu)";
            _lblSelectedInfo.ForeColor = UiTheme.NeutralGray;
        }

        public void RefreshGrid()
        {
            _dgvVehicles.SelectionChanged -= DgvVehicles_SelectionChanged;
            _dgvVehicles.Rows.Clear();

            foreach (Vehicle v in _manager.GetAllVehicles())
            {
                int rowIndex = _dgvVehicles.Rows.Add(
                    v.Id,
                    v.PlateNumber,
                    v.VehicleType,
                    v.Brand,
                    v.Model,
                    v.Year,
                    string.Format("{0:N2} ₺", v.DailyRate),
                    v.SpecialDetail,
                    v.StatusText
                );

                if (v.IsAvailable)
                    _dgvVehicles.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.FromArgb(52, 211, 153);
                else
                    _dgvVehicles.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.FromArgb(248, 113, 113);
            }

            _dgvVehicles.ClearSelection();
            _dgvVehicles.SelectionChanged += DgvVehicles_SelectionChanged;
        }
    }
}
