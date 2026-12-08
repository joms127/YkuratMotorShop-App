using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace YkuratMotorShop
{
    public class LandingForm : Form
    {
        private Image? _logoImage;
        private Image? _heroImage;

        private readonly Color _bgDark = Color.FromArgb(16, 13, 14);
        private readonly Color _bgTint = Color.FromArgb(48, 16, 20);
        private readonly Color _cardDark = Color.FromArgb(26, 20, 22);
        private readonly Color _crimson = Color.FromArgb(214, 34, 44);
        private readonly Color _crimsonGlow = Color.FromArgb(65, 214, 34, 44);

        private Panel _leftPanel = null!;
        private Button _btnTopLogin = null!;
        private Button _btnMin = null!;
        private Button _btnClose = null!;

        private readonly Dictionary<int, Label> _navLabels = new();
        private int _activeTab = 1; // 1 = HOME, 2 = ABOUT, 3 = SERVICES, 4 = CONTACTS

        public LandingForm()
        {
            Text = "YkuratMotorShop";
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1024, 640);
            DoubleBuffered = true;
            BackColor = _bgDark;
            SetStyle(ControlStyles.ResizeRedraw, true);

            LoadImages();
            BuildShell();
            SwitchTab(1);
        }

        private void LoadImages()
        {
            string? logoPath = FindAsset("ykuratlogo.png", "ykuratlogo.jpg", "logo.png");
            string? heroPath = FindAsset("hero_moto.png", "ykuratlogo.png", "ykuratlogo.jpg", "logo.png");

            if (logoPath != null) _logoImage = Image.FromFile(logoPath);
            if (heroPath != null) _heroImage = Image.FromFile(heroPath);
        }

        private static string? FindAsset(params string[] fileNames)
        {
            string baseDir = AppContext.BaseDirectory;
            string[] searchDirs =
            {
                Path.Combine(baseDir, "Assets"),
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Assets"))
            };

            foreach (string dir in searchDirs)
                foreach (string name in fileNames)
                {
                    string full = Path.Combine(dir, name);
                    if (File.Exists(full)) return full;
                }
            return null;
        }

        private void BuildShell()
        {
            AddNavLink(1, "HOME", 160);
            AddNavLink(2, "ABOUT", 250);
            AddNavLink(3, "SERVICES", 345);
            AddNavLink(4, "CONTACTS", 460);

            _btnTopLogin = new Button
            {
                Text = "Staff Login  →",
                Size = new Size(138, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = _crimson,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnTopLogin.FlatAppearance.BorderSize = 0;
            _btnTopLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 48, 58);
            _btnTopLogin.Click += (_, _) => OpenLogin();

            _btnMin = CreateTopIconButton("—", () => WindowState = FormWindowState.Minimized, Color.FromArgb(45, 255, 255, 255));
            _btnClose = CreateTopIconButton("✕", () => { DialogResult = DialogResult.Cancel; Close(); }, _crimson);

            _leftPanel = new Panel
            {
                BackColor = Color.Transparent
            };

            Controls.AddRange(new Control[] { _btnTopLogin, _btnMin, _btnClose, _leftPanel });
            PositionDynamicControls();
        }

        private void AddNavLink(int tabIndex, string text, int x)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(x, 42),
                AutoSize = true,
                ForeColor = Color.FromArgb(205, 202, 210),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            lbl.MouseEnter += (_, _) => lbl.ForeColor = Color.White;
            lbl.MouseLeave += (_, _) =>
                lbl.ForeColor = _activeTab == tabIndex ? Color.White : Color.FromArgb(190, 188, 196);
            lbl.Click += (_, _) => SwitchTab(tabIndex);

            _navLabels[tabIndex] = lbl;
            Controls.Add(lbl);
        }

        private Button CreateTopIconButton(string text, Action onClick, Color hoverColor)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(38, 38),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Silver,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.Click += (_, _) => onClick();
            return btn;
        }

        private void OpenLogin()
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void SwitchTab(int tab)
        {
            _activeTab = tab;

            foreach (var kv in _navLabels)
                kv.Value.ForeColor = kv.Key == tab ? Color.White : Color.FromArgb(185, 182, 190);

            _leftPanel.Controls.Clear();

            switch (tab)
            {
                case 1: BuildHomeView(); break;
                case 2: BuildAboutView(); break;
                case 3: BuildServicesView(); break;
                case 4: BuildContactsView(); break;
            }

            Invalidate();
        }

        private void BuildHomeView()
        {
            int top = Math.Max(40, (_leftPanel.Height - 360) / 2);

            _leftPanel.Controls.Add(new Panel
            {
                Location = new Point(0, top),
                Size = new Size(48, 4),
                BackColor = _crimson
            });

            _leftPanel.Controls.Add(new Label
            {
                Text = "Y K U R A T   R O A D   C Y C L E",
                Location = new Point(0, top + 18),
                AutoSize = true,
                ForeColor = Color.FromArgb(230, 115, 120),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            });

            _leftPanel.Controls.Add(new Label
            {
                Text = "YKURAT",
                Location = new Point(-6, top + 46),
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 46, FontStyle.Bold)
            });

            _leftPanel.Controls.Add(new Label
            {
                Text = "MOTORSHOP",
                Location = new Point(-6, top + 114),
                AutoSize = true,
                ForeColor = _crimson,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 46, FontStyle.Bold)
            });

            _leftPanel.Controls.Add(new Label
            {
                Text = "Streamlined motorcycle parts inventory, real-time stock control, and fast point-of-sale checkout built for daily shop operations.",
                Location = new Point(0, top + 206),
                Size = new Size(Math.Min(500, _leftPanel.Width - 10), 68),
                ForeColor = Color.FromArgb(190, 186, 192),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 12f)
            });

            var pnlCta = new Panel
            {
                Location = new Point(0, top + 292),
                Size = new Size(280, 72),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            bool hovered = false;
            pnlCta.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                using var outerPen = new Pen(hovered ? Color.FromArgb(160, 214, 34, 44) : Color.FromArgb(65, 255, 255, 255), 1.5f);
                g.DrawEllipse(outerPen, 2, 2, 64, 64);

                using (var fill = new SolidBrush(hovered ? _crimson : Color.FromArgb(36, 22, 24)))
                    g.FillEllipse(fill, 9, 9, 50, 50);

                using var innerPen = new Pen(hovered ? Color.FromArgb(255, 120, 125) : _crimson, 1.8f);
                g.DrawEllipse(innerPen, 9, 9, 50, 50);

                TextRenderer.DrawText(g, "→", new Font("Segoe UI", 15, FontStyle.Bold),
                    new Rectangle(9, 8, 50, 50), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g, "Enter System", new Font("Segoe UI", 13f, FontStyle.Bold),
                    new Point(82, 13), Color.White);

                TextRenderer.DrawText(g, "Staff POS & Inventory Portal", new Font("Segoe UI", 9f),
                    new Point(82, 39), Color.FromArgb(158, 155, 162));
            };
            pnlCta.MouseEnter += (_, _) => { hovered = true; pnlCta.Invalidate(); };
            pnlCta.MouseLeave += (_, _) => { hovered = false; pnlCta.Invalidate(); };
            pnlCta.Click += (_, _) => OpenLogin();
            _leftPanel.Controls.Add(pnlCta);
        }

        private void BuildAboutView()
        {
            int top = Math.Max(30, (_leftPanel.Height - 410) / 2);
            int cardW = Math.Min(520, _leftPanel.Width - 10);

            _leftPanel.Controls.Add(new Label
            {
                Text = "A B O U T   U S",
                Location = new Point(0, top),
                AutoSize = true,
                ForeColor = Color.FromArgb(230, 115, 120),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            });

            _leftPanel.Controls.Add(new Label
            {
                Text = "Built for Riders & Mechanics",
                Location = new Point(-3, top + 26),
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 28, FontStyle.Bold)
            });

            _leftPanel.Controls.Add(new Label
            {
                Text = "YkuratMotorShop specializes in quality motorcycle replacement parts, oils, tires, and dependable counter service. Our digital POS and inventory system ensures accurate pricing, real-time stock tracking, and instant customer receipts.",
                Location = new Point(0, top + 86),
                Size = new Size(cardW, 92),
                ForeColor = Color.FromArgb(192, 188, 195),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11.5f)
            });

            string productCount = SafeCount("SELECT COUNT(*) FROM dbo.Products WHERE IsActive = 1");
            string categoryCount = SafeCount("SELECT COUNT(*) FROM dbo.Categories");
            string customerCount = SafeCount("SELECT COUNT(*) FROM dbo.Customers");

            int miniW = (cardW - 24) / 3;
            _leftPanel.Controls.Add(CreateDarkMiniCard(productCount, "Active Parts", 0, top + 196, miniW));
            _leftPanel.Controls.Add(CreateDarkMiniCard(categoryCount, "Categories", miniW + 12, top + 196, miniW));
            _leftPanel.Controls.Add(CreateDarkMiniCard(customerCount, "Registered Riders", (miniW + 12) * 2, top + 196, miniW));

            var btnGo = CreateAccentButton("Proceed to Staff Login  →", 0, top + 318, 240);
            btnGo.Click += (_, _) => OpenLogin();
            _leftPanel.Controls.Add(btnGo);
        }

        private void BuildServicesView()
        {
            int top = Math.Max(20, (_leftPanel.Height - 430) / 2);
            int cardW = Math.Min(530, _leftPanel.Width - 10);

            _leftPanel.Controls.Add(new Label
            {
                Text = "O U R   S E R V I C E S   &   P A R T S",
                Location = new Point(0, top),
                AutoSize = true,
                ForeColor = Color.FromArgb(230, 115, 120),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            });

            _leftPanel.Controls.Add(new Label
            {
                Text = "What We Offer at Ykurat",
                Location = new Point(-3, top + 26),
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 28, FontStyle.Bold)
            });

            var items = new List<(string Title, string Desc)>();
            try
            {
                DataTable dt = DbHelper.GetTable("SELECT TOP 4 CategoryName, ISNULL(Description, 'Quality motorcycle parts & accessories') AS Description FROM dbo.Categories ORDER BY CategoryId");
                foreach (DataRow r in dt.Rows)
                    items.Add((r["CategoryName"].ToString() ?? "Parts", r["Description"].ToString() ?? ""));
            }
            catch { }

            if (items.Count == 0)
            {
                items.Add(("Engine Parts & Tune-Up", "Pistons, spark plugs, filters, belts, and gaskets"));
                items.Add(("Oils & Lubricants", "Fully synthetic engine oils, gear oils, and brake fluids"));
                items.Add(("Tires & Brake Systems", "Tubeless tires, inner tubes, brake pads, and discs"));
                items.Add(("Electrical & Accessories", "Batteries, LED bulbs, mirrors, and rider gear"));
            }

            int y = top + 90;
            foreach (var (title, desc) in items)
            {
                var card = new Panel
                {
                    Location = new Point(0, y),
                    Size = new Size(cardW, 68),
                    BackColor = _cardDark
                };
                card.Paint += (_, e) =>
                {
                    using var bar = new SolidBrush(_crimson);
                    e.Graphics.FillRectangle(bar, 0, 0, 4, card.Height);
                    using var border = new Pen(Color.FromArgb(45, 255, 255, 255), 1);
                    e.Graphics.DrawRectangle(border, 0, 0, card.Width - 1, card.Height - 1);
                };

                card.Controls.Add(new Label
                {
                    Text = title,
                    Location = new Point(18, 10),
                    AutoSize = true,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold)
                });

                card.Controls.Add(new Label
                {
                    Text = desc,
                    Location = new Point(18, 36),
                    Size = new Size(cardW - 30, 22),
                    ForeColor = Color.FromArgb(170, 168, 175),
                    Font = new Font("Segoe UI", 9.5f)
                });

                _leftPanel.Controls.Add(card);
                y += 78;
            }
        }

        private void BuildContactsView()
        {
            int top = Math.Max(20, (_leftPanel.Height - 455) / 2);
            int cardW = Math.Min(520, _leftPanel.Width - 10);

            _leftPanel.Controls.Add(new Label
            {
                Text = "C O N T A C T   Y K U R A T",
                Location = new Point(0, top),
                AutoSize = true,
                ForeColor = Color.FromArgb(230, 115, 120),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            });

            _leftPanel.Controls.Add(new Label
            {
                Text = "Visit or Reach Our Shop",
                Location = new Point(-3, top + 26),
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 28, FontStyle.Bold)
            });

            var infoCard = new Panel
            {
                Location = new Point(0, top + 86),
                Size = new Size(cardW, 134),
                BackColor = _cardDark
            };
            infoCard.Paint += (_, e) =>
            {
                using var bar = new SolidBrush(_crimson);
                e.Graphics.FillRectangle(bar, 0, 0, 4, infoCard.Height);
                using var border = new Pen(Color.FromArgb(45, 255, 255, 255), 1);
                e.Graphics.DrawRectangle(border, 0, 0, infoCard.Width - 1, infoCard.Height - 1);
            };

            infoCard.Controls.Add(new Label
            {
                Text = "Location:   YkuratMotorShop, Cebu City\nHours:       Monday – Saturday, 8:00 AM – 6:00 PM\nPhone:       0917-123-4567   |   Email: ykuratmotorshop@gmail.com",
                Location = new Point(18, 16),
                Size = new Size(cardW - 36, 72),
                ForeColor = Color.FromArgb(220, 218, 224),
                Font = new Font("Segoe UI", 10f)
            });

            var btnCopyPhone = new Button
            {
                Text = "Copy Phone Number",
                Location = new Point(18, 90),
                Size = new Size(165, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 24, 28),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCopyPhone.FlatAppearance.BorderColor = _crimson;
            btnCopyPhone.FlatAppearance.BorderSize = 1;
            btnCopyPhone.Click += (_, _) =>
            {
                Clipboard.SetText("0917-123-4567");
                btnCopyPhone.Text = "✓ Phone Copied!";
            };
            infoCard.Controls.Add(btnCopyPhone);
            _leftPanel.Controls.Add(infoCard);

            _leftPanel.Controls.Add(new Label
            {
                Text = "Quick Inquiry / Parts Request",
                Location = new Point(0, top + 236),
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            });

            var txtName = new TextBox
            {
                Location = new Point(0, top + 266),
                Width = cardW,
                Font = new Font("Segoe UI", 10.5f),
                BackColor = _cardDark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Your Name / Contact Number"
            };

            var txtMsg = new TextBox
            {
                Location = new Point(0, top + 306),
                Size = new Size(cardW, 68),
                Multiline = true,
                Font = new Font("Segoe UI", 10f),
                BackColor = _cardDark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Ask about a motorcycle part, price, or service schedule..."
            };

            var lblStatus = new Label
            {
                Text = "",
                Location = new Point(195, top + 394),
                Size = new Size(cardW - 195, 26),
                ForeColor = Color.FromArgb(74, 222, 128),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            var btnSend = CreateAccentButton("Send Inquiry", 0, top + 386, 180);
            btnSend.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtMsg.Text))
                {
                    lblStatus.ForeColor = Color.FromArgb(255, 120, 120);
                    lblStatus.Text = "Please fill in your name and message.";
                    return;
                }
                lblStatus.ForeColor = Color.FromArgb(74, 222, 128);
                lblStatus.Text = "✓ Inquiry received! Our staff will reach out soon.";
                txtName.Clear();
                txtMsg.Clear();
            };

            _leftPanel.Controls.AddRange(new Control[] { txtName, txtMsg, btnSend, lblStatus });
        }

        private Panel CreateDarkMiniCard(string value, string label, int x, int y, int width)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, 98),
                BackColor = _cardDark
            };
            card.Paint += (_, e) =>
            {
                using var bar = new SolidBrush(_crimson);
                e.Graphics.FillRectangle(bar, 0, 0, card.Width, 3);
                using var border = new Pen(Color.FromArgb(45, 255, 255, 255), 1);
                e.Graphics.DrawRectangle(border, 0, 0, card.Width - 1, card.Height - 1);
            };
            card.Controls.Add(new Label
            {
                Text = value,
                Location = new Point(14, 16),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold)
            });
            card.Controls.Add(new Label
            {
                Text = label,
                Location = new Point(16, 62),
                AutoSize = true,
                ForeColor = Color.FromArgb(165, 162, 170),
                Font = new Font("Segoe UI", 9f)
            });
            return card;
        }

        private Button CreateAccentButton(string text, int x, int y, int width)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = _crimson,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 48, 58);
            return btn;
        }

        private static string SafeCount(string sql)
        {
            try
            {
                object val = DbHelper.Scalar(sql);
                return val == null || val == DBNull.Value ? "0" : val.ToString()!;
            }
            catch { return "0"; }
        }

        private void PositionDynamicControls()
        {
            if (_btnTopLogin == null || _leftPanel == null) return;

            int w = ClientSize.Width;
            int h = ClientSize.Height;

            _btnClose.Location = new Point(w - 58, 32);
            _btnMin.Location = new Point(w - 102, 32);
            _btnTopLogin.Location = new Point(w - 256, 32);

            int heroX = (int)(w * 0.56);
            int leftW = Math.Max(460, heroX - 130);
            _leftPanel.Location = new Point(84, 108);
            _leftPanel.Size = new Size(leftW, Math.Max(440, h - 205));
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            PositionDynamicControls();
            if (_leftPanel != null && _leftPanel.Controls.Count > 0)
                SwitchTab(_activeTab);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = ClientSize.Width;
            int h = ClientSize.Height;

            using (var bgBrush = new LinearGradientBrush(ClientRectangle, _bgDark, _bgTint, 16f))
                g.FillRectangle(bgBrush, ClientRectangle);

            var logoRect = new Rectangle(64, 26, 52, 52);
            using (var ring = new Pen(_crimson, 2.2f))
                g.DrawEllipse(ring, logoRect);
            if (_logoImage != null)
                DrawImageInCircle(g, _logoImage, new Rectangle(66, 28, 48, 48));

            if (_navLabels.TryGetValue(_activeTab, out var activeLbl))
            {
                using var underBrush = new SolidBrush(_crimson);
                g.FillRectangle(underBrush, activeLbl.Left, activeLbl.Bottom + 5, activeLbl.Width, 3);
            }

            int diameter = Math.Clamp((int)Math.Min(w * 0.36, h * 0.62), 340, 520);
            int circleX = (int)(w * 0.56);
            int circleY = (h - diameter) / 2;

            using (var glowPen = new Pen(_crimsonGlow, 18f))
                g.DrawEllipse(glowPen, circleX - 6, circleY - 6, diameter + 12, diameter + 12);

            using (var circleBrush = new SolidBrush(_crimson))
                g.FillEllipse(circleBrush, circleX, circleY, diameter, diameter);

            if (_heroImage != null)
            {
                int pad = Math.Max(22, diameter / 18);
                DrawImageInCircle(g, _heroImage,
                    new Rectangle(circleX + pad, circleY + pad, diameter - pad * 2, diameter - pad * 2));
            }

            using (var smallCircle = new SolidBrush(_crimson))
                g.FillEllipse(smallCircle, (int)(w * 0.43), h - 82, 160, 160);

            int barY = h - 54;
            using (var font = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, $"0{_activeTab}", font, new Point(64, barY - 9), Color.White);
                TextRenderer.DrawText(g, "04", font, new Point(304, barY - 9), Color.FromArgb(145, 142, 150));
            }
            using (var trackPen = new Pen(Color.FromArgb(55, 255, 255, 255), 2.5f))
                g.DrawLine(trackPen, 96, barY, 292, barY);

            int progressW = (int)((292 - 96) * (_activeTab / 4.0));
            using (var activePen = new Pen(_crimson, 3f))
                g.DrawLine(activePen, 96, barY, 96 + progressW, barY);
        }

        private static void DrawImageInCircle(Graphics g, Image img, Rectangle bounds)
        {
            var state = g.Save();
            using var clipPath = new GraphicsPath();
            clipPath.AddEllipse(bounds);
            g.SetClip(clipPath);

            float scale = Math.Max((float)bounds.Width / img.Width, (float)bounds.Height / img.Height);
            int drawW = (int)(img.Width * scale);
            int drawH = (int)(img.Height * scale);
            int drawX = bounds.X + (bounds.Width - drawW) / 2;
            int drawY = bounds.Y + (bounds.Height - drawH) / 2;

            g.DrawImage(img, drawX, drawY, drawW, drawH);
            g.Restore(state);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _logoImage?.Dispose();
                _heroImage?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}