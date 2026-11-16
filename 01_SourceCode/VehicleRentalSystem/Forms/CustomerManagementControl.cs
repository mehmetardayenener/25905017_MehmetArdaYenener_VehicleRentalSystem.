using System;
using System.Drawing;
using System.Windows.Forms;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms
{
    /// <summary>
    /// MODÜL 3: MÜŞTERİ YÖNETİMİ
    /// Müşteri ekleme, listeleme, güncelleme ve silme işlemlerini yürütür.
    /// Aktif veya geçmiş kiralaması bulunan müşterilerin silinmesini engeller.
    /// </summary>
    public class CustomerManagementControl : UserControl
    {
        private readonly RentalManager _manager;

        private TextBox _txtFirstName;
        private TextBox _txtLastName;
        private TextBox _txtPhone;
        private TextBox _txtLicenseNo;
        private DataGridView _dgvCustomers;
        private Label _lblSelectedCustomer;
        private int _selectedCustomerId = -1;

        public CustomerManagementControl(RentalManager manager)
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
                Text = "👤  Müşteri Yönetimi — Müşteri Kayıt, Güncelleme ve Silme",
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
                Height = 165,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(18)
            };
            UiTheme.AttachCardBorder(formCard, UiTheme.PrimaryBlue);

            Label lblFormHeader = new Label
            {
                Text = "Müşteri Bilgileri Formu (Ad, Soyad, Telefon ve Ehliyet No Doğrulamalı)",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(16, 12),
                AutoSize = true
            };
            formCard.Controls.Add(lblFormHeader);

            _lblSelectedCustomer = new Label
            {
                Text = "Seçili Müşteri: Yok (Yeni Kayıt Modu)",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = UiTheme.NeutralGray,
                Location = new Point(560, 14),
                AutoSize = true
            };
            formCard.Controls.Add(_lblSelectedCustomer);

            AddFieldLabel(formCard, "Adı (Örn: Ahmet):", 16, 46);
            _txtFirstName = new TextBox
            {
                Location = new Point(16, 68),
                Width = 175,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.CustomSource
            };
            AutoCompleteStringCollection firstNames = new AutoCompleteStringCollection();
            firstNames.AddRange(VehicleCatalog.GetCommonFirstNames());
            _txtFirstName.AutoCompleteCustomSource = firstNames;
            UiTheme.StyleInputControl(_txtFirstName);
            formCard.Controls.Add(_txtFirstName);

            AddFieldLabel(formCard, "Soyadı (Örn: Yılmaz):", 211, 46);
            _txtLastName = new TextBox
            {
                Location = new Point(211, 68),
                Width = 175,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.CustomSource
            };
            AutoCompleteStringCollection lastNames = new AutoCompleteStringCollection();
            lastNames.AddRange(VehicleCatalog.GetCommonLastNames());
            _txtLastName.AutoCompleteCustomSource = lastNames;
            UiTheme.StyleInputControl(_txtLastName);
            formCard.Controls.Add(_txtLastName);

            AddFieldLabel(formCard, "Telefon (05XX XXX XX XX):", 406, 46);
            _txtPhone = new TextBox { Location = new Point(406, 68), Width = 185 };
            UiTheme.StyleInputControl(_txtPhone);
            formCard.Controls.Add(_txtPhone);

            AddFieldLabel(formCard, "Ehliyet No (Örn: TR-341092):", 611, 46);
            _txtLicenseNo = new TextBox { Location = new Point(611, 68), Width = 185 };
            UiTheme.StyleInputControl(_txtLicenseNo);
            formCard.Controls.Add(_txtLicenseNo);

            Button btnAdd = UiTheme.CreateActionButton("➕ Müşteri Ekle", UiTheme.SuccessGreen, 145, 36);
            btnAdd.Location = new Point(16, 112);
            btnAdd.Click += BtnAdd_Click;
            formCard.Controls.Add(btnAdd);

            Button btnUpdate = UiTheme.CreateActionButton("✏️ Güncelle", UiTheme.ActionBlue, 145, 36);
            btnUpdate.Location = new Point(172, 112);
            btnUpdate.Click += BtnUpdate_Click;
            formCard.Controls.Add(btnUpdate);

            Button btnDelete = UiTheme.CreateActionButton("🗑️ Müşteriyi Sil", UiTheme.DangerRed, 145, 36);
            btnDelete.Location = new Point(328, 112);
            btnDelete.Click += BtnDelete_Click;
            formCard.Controls.Add(btnDelete);

            Button btnClear = UiTheme.CreateActionButton("🔄 Formu Temizle", Color.FromArgb(71, 85, 105), 145, 36);
            btnClear.Location = new Point(484, 112);
            btnClear.Click += (s, e) => ClearForm();
            formCard.Controls.Add(btnClear);

            // Alt Liste Kartı
            Panel gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(16)
            };
            UiTheme.AttachCardBorder(gridCard, UiTheme.SuccessGreen);

            Label lblGridTitle = new Label
            {
                Text = "📋  Kayıtlı Müşteriler Listesi (İşlem yapmak istediğiniz müşteriye tıklayınız)",
                Font = UiTheme.SectionFont,
                ForeColor = UiTheme.PrimaryBlue,
                Dock = DockStyle.Top,
                Height = 30
            };

            _dgvCustomers = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleDataGridView(_dgvCustomers);
            _dgvCustomers.Columns.Add("Id", "Müşteri ID");
            _dgvCustomers.Columns["Id"].FillWeight = 45;
            _dgvCustomers.Columns.Add("FirstName", "Adı");
            _dgvCustomers.Columns.Add("LastName", "Soyadı");
            _dgvCustomers.Columns.Add("Phone", "Telefon Numarası");
            _dgvCustomers.Columns.Add("License", "Ehliyet Numarası");

            _dgvCustomers.SelectionChanged += DgvCustomers_SelectionChanged;

            gridCard.Controls.Add(_dgvCustomers);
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

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Customer c = _manager.AddCustomer(
                    _txtFirstName.Text,
                    _txtLastName.Text,
                    _txtPhone.Text,
                    _txtLicenseNo.Text
                );

                MessageBox.Show(
                    string.Format("'{0}' (Ehliyet: {1}) isimli müşteri başarıyla sisteme kaydedildi!", c.FullName, c.LicenseNumber),
                    "Müşteri Kaydı Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Müşteri Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedCustomerId <= 0)
                    throw new InvalidOperationException("Lütfen önce tablodan güncellenecek bir müşteri seçiniz!");

                _manager.UpdateCustomer(
                    _selectedCustomerId,
                    _txtFirstName.Text,
                    _txtLastName.Text,
                    _txtPhone.Text,
                    _txtLicenseNo.Text
                );

                MessageBox.Show("Müşteri bilgileri başarıyla güncellendi!", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Müşteri Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedCustomerId <= 0)
                    throw new InvalidOperationException("Lütfen önce tablodan silinecek bir müşteri seçiniz!");

                Customer c = _manager.GetCustomerById(_selectedCustomerId);
                if (c == null)
                    throw new InvalidOperationException("Seçili müşteri bulunamadı!");

                DialogResult confirm = MessageBox.Show(
                    string.Format("'{0}' isimli müşteriyi silmek istediğinize emin misiniz?", c.FullName),
                    "Müşteri Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    _manager.DeleteCustomer(_selectedCustomerId);
                    MessageBox.Show("Müşteri kaydı başarıyla silindi.", "Silme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Müşteri Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvCustomers.SelectedRows.Count == 0)
                return;

            object val = _dgvCustomers.SelectedRows[0].Cells["Id"].Value;
            if (val == null) return;

            int id;
            if (int.TryParse(val.ToString(), out id))
            {
                Customer c = _manager.GetCustomerById(id);
                if (c != null)
                {
                    _selectedCustomerId = c.Id;
                    _txtFirstName.Text = c.FirstName;
                    _txtLastName.Text = c.LastName;
                    _txtPhone.Text = c.Phone;
                    _txtLicenseNo.Text = c.LicenseNumber;
                    _lblSelectedCustomer.Text = string.Format("Seçili Müşteri: #{0} - {1}", c.Id, c.FullName);
                    _lblSelectedCustomer.ForeColor = UiTheme.PrimaryBlue;
                }
            }
        }

        public void ClearForm()
        {
            _selectedCustomerId = -1;
            _txtFirstName.Clear();
            _txtLastName.Clear();
            _txtPhone.Clear();
            _txtLicenseNo.Clear();
            _dgvCustomers.ClearSelection();
            _lblSelectedCustomer.Text = "Seçili Müşteri: Yok (Yeni Kayıt Modu)";
            _lblSelectedCustomer.ForeColor = UiTheme.NeutralGray;
        }

        public void RefreshGrid()
        {
            _dgvCustomers.SelectionChanged -= DgvCustomers_SelectionChanged;
            _dgvCustomers.Rows.Clear();

            foreach (Customer c in _manager.GetAllCustomers())
            {
                _dgvCustomers.Rows.Add(
                    c.Id,
                    c.FirstName,
                    c.LastName,
                    c.Phone,
                    c.LicenseNumber
                );
            }

            _dgvCustomers.ClearSelection();
            _dgvCustomers.SelectionChanged += DgvCustomers_SelectionChanged;
        }
    }
}
