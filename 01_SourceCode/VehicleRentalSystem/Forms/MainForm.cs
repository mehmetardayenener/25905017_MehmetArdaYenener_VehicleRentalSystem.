using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms
{
    /// <summary>
    /// Uygulamanın ana penceresi. Sol menü (Sidebar) üzerinden 5 temel modül arasında
    /// hızlı ve düzenli geçiş yapılmasını sağlar.
    /// </summary>
    public class MainForm : Form
    {
        private readonly RentalManager _manager;
        private Panel _contentPanel;
        private readonly List<Button> _navButtons = new List<Button>();
        private readonly List<UserControl> _moduleViews = new List<UserControl>();

        public RentalManager Manager { get { return _manager; } }

        public MainForm()
        {
            _manager = new RentalManager();

            Text = "Araç Kiralama Yönetim Sistemi (Vehicle Rental Management System) — BGY203 / YBS223";
            Size = new Size(1240, 760);
            MinimumSize = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.ContentBg;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            BuildLayout();
            ShowModule(0);
        }

        private void BuildLayout()
        {
            // Sol Navigasyon Paneli (Sidebar)
            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 245,
                BackColor = UiTheme.SidebarBg
            };

            // Logo / Başlık Kutusu
            Panel brandPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(10, 15, 29),
                Padding = new Padding(16, 18, 16, 12)
            };

            Label lblAppTitle = new Label
            {
                Text = "🚘 ARAÇ KİRALAMA\nYÖNETİM SİSTEMİ",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(16, 16),
                AutoSize = true
            };
            brandPanel.Controls.Add(lblAppTitle);

            Label lblSub = new Label
            {
                Text = "BGY203 • OOP Kurumsal Sürüm",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(56, 189, 248),
                Location = new Point(18, 68),
                AutoSize = true
            };
            brandPanel.Controls.Add(lblSub);
            sidebar.Controls.Add(brandPanel);

            // Alt Öğrenci Bilgisi Kutusu
            Panel footerPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 82,
                BackColor = Color.FromArgb(7, 11, 22),
                Padding = new Padding(14)
            };
            Label lblStudent = new Label
            {
                Text = "Geliştirici:\nMehmet Arda Yenener\nÖğrenci No: 25905017",
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(14, 12),
                AutoSize = true
            };
            footerPanel.Controls.Add(lblStudent);
            sidebar.Controls.Add(footerPanel);

            // Modül Görünümlerini Oluştur
            _moduleViews.Add(new DashboardControl(_manager, ShowModule));
            _moduleViews.Add(new VehicleManagementControl(_manager));
            _moduleViews.Add(new CustomerManagementControl(_manager));
            _moduleViews.Add(new RentalCreationControl(_manager));
            _moduleViews.Add(new VehicleReturnControl(_manager));

            // Menü Butonları
            string[] menuTitles = new string[]
            {
                "  📊   1. Ana Sayfa (Dashboard)",
                "  🚗   2. Araç Yönetimi",
                "  👤   3. Müşteri Yönetimi",
                "  🔑   4. Araç Kiralama",
                "  ↩️   5. Araç İade İşlemleri"
            };

            int topOffset = 118;
            for (int i = 0; i < menuTitles.Length; i++)
            {
                int moduleIndex = i;
                Button navBtn = new Button
                {
                    Text = menuTitles[i],
                    TextAlign = ContentAlignment.MiddleLeft,
                    Location = new Point(12, topOffset),
                    Size = new Size(221, 46),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(226, 232, 240),
                    BackColor = UiTheme.SidebarBg,
                    Cursor = Cursors.Hand
                };
                navBtn.FlatAppearance.BorderSize = 0;
                navBtn.Paint += (s, e) =>
                {
                    Button b = (Button)s;
                    if (b.BackColor == UiTheme.SidebarActive)
                    {
                        using (SolidBrush barBrush = new SolidBrush(Color.FromArgb(56, 189, 248)))
                        {
                            e.Graphics.FillRectangle(barBrush, 0, 0, 5, b.Height);
                        }
                    }
                };
                navBtn.Click += (s, e) => ShowModule(moduleIndex);
                sidebar.Controls.Add(navBtn);
                _navButtons.Add(navBtn);
                topOffset += 54;
            }

            // Sağ Ana İçerik Paneli
            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.ContentBg
            };

            foreach (UserControl view in _moduleViews)
            {
                view.Visible = false;
                _contentPanel.Controls.Add(view);
            }

            Controls.Add(_contentPanel);
            Controls.Add(sidebar);
        }

        public void ShowModule(int index)
        {
            if (index < 0 || index >= _moduleViews.Count)
                return;

            for (int i = 0; i < _moduleViews.Count; i++)
            {
                bool active = (i == index);
                _moduleViews[i].Visible = active;
                _navButtons[i].BackColor = active ? UiTheme.SidebarActive : UiTheme.SidebarBg;
                _navButtons[i].ForeColor = active ? Color.White : Color.FromArgb(203, 213, 225);
            }
        }
    }
}
