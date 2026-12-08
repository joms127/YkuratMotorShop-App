using System;
<<<<<<< HEAD
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
=======
>>>>>>> 7f7f7a052315859f3b95432733e128ad3ccc0346
using System.Windows.Forms;

namespace YkuratMotorShop
{
<<<<<<< HEAD
    public class MainForm : Form
    {
        public bool LoggedOut { get; private set; }

        private Panel _sidebar = null!;
        private Panel _topBar = null!;
        private Panel _contentPanel = null!;
        private Label _lblBreadcrumb = null!;
        private Button? _activeNavBtn;
        private Button _btnPosNav = null!;
        private Form? _activeChild;
        private Image? _logoImage;

        // Dark Obsidian + Crimson Palette (matches your reference)
        private readonly Color _bgCanvas = Color.FromArgb(13, 11, 12);
        private readonly Color _bgPanel = Color.FromArgb(18, 15, 16);
        private readonly Color _bgCard = Color.FromArgb(24, 20, 22);
        private readonly Color _bgInput = Color.FromArgb(30, 25, 27);
        private readonly Color _borderDark = Color.FromArgb(46, 36, 40);
        private readonly Color _crimson = Color.FromArgb(217, 30, 42);
        private readonly Color _crimsonSoft = Color.FromArgb(42, 20, 24);
        private readonly Color _textPrimary = Color.FromArgb(245, 245, 247);
        private readonly Color _textMuted = Color.FromArgb(152, 146, 152);
        private readonly Color _emerald = Color.FromArgb(74, 222, 128);

        public MainForm()
        {
            Text = $"YkuratMotorShop — {Session.FullName} ({Session.Role})";
            AutoScaleMode = AutoScaleMode.None;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1160, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _bgCanvas;
            DoubleBuffered = true;

            LoadLogo();
            BuildLayout();
            ShowDashboard();
        }

        private void LoadLogo()
        {
            string baseDir = AppContext.BaseDirectory;
            string[] dirs =
            {
                Path.Combine(baseDir, "Assets"),
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Assets"))
            };
            string[] names = { "ykuratlogo.png", "ykuratlogo.jpg", "logo.png" };

            foreach (string d in dirs)
                foreach (string n in names)
                {
                    string full = Path.Combine(d, n);
                    if (File.Exists(full))
                    {
                        _logoImage = Image.FromFile(full);
                        return;
                    }
                }
        }

        private void BuildLayout()
        {
            // 1. Left Dark Sidebar
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 248,
                BackColor = _bgPanel
            };
            _sidebar.Paint += (_, e) =>
            {
                using var pen = new Pen(_borderDark, 1);
                e.Graphics.DrawLine(pen, _sidebar.Width - 1, 0, _sidebar.Width - 1, _sidebar.Height);
            };

            // Top User & Brand Header
            var pnlBrand = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = _bgPanel
            };
            pnlBrand.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                var logoRect = new Rectangle(20, 22, 48, 48);
                using (var ring = new Pen(_crimson, 2.2f))
                    g.DrawEllipse(ring, logoRect);

                if (_logoImage != null)
                {
                    var state = g.Save();
                    using var clip = new GraphicsPath();
                    clip.AddEllipse(new Rectangle(22, 24, 44, 44));
                    g.SetClip(clip);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(_logoImage, 22, 24, 44, 44);
                    g.Restore(state);
                }

                TextRenderer.DrawText(g, "YKURAT", new Font("Segoe UI", 13.5f, FontStyle.Bold),
                    new Point(78, 22), _textPrimary);
                TextRenderer.DrawText(g, Session.FullName ?? "Administrator", new Font("Segoe UI", 8.5f),
                    new Point(79, 47), _textMuted);
            };

            // Navigation Links
            var pnlNav = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _bgPanel
            };

            pnlNav.Controls.Add(new Label
            {
                Text = "DASHBOARDS",
                Location = new Point(22, 12),
                AutoSize = true,
                ForeColor = Color.FromArgb(105, 98, 104),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold)
            });

            var btnDashboard = CreateNavButton("  Dashboard", 38, () => ShowDashboard());
            _btnPosNav = CreateNavButton("  POS / Sales", 90, () => OpenChildForm(new PosForm(), "Dashboard  /  POS & Checkout"));
            var btnProducts = CreateNavButton("  Inventory", 142, () => OpenChildForm(new ProductsForm(), "Dashboard  /  Products & Inventory"));
            var btnCustomers = CreateNavButton("  Customers", 194, () => OpenChildForm(new CustomersForm(), "Dashboard  /  Customer Directory"));

            pnlNav.Controls.AddRange(new Control[] { btnDashboard, _btnPosNav, btnProducts, btnCustomers });
            SetActiveButton(btnDashboard);

            // Bottom Footer (Role Badge + Sign Out)
            var pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 104,
                BackColor = _bgPanel
            };
            pnlFooter.Paint += (_, e) =>
            {
                using var pen = new Pen(_borderDark, 1);
                e.Graphics.DrawLine(pen, 18, 0, pnlFooter.Width - 18, 0);
            };

            pnlFooter.Controls.Add(new Label
            {
                Text = $"●  {Session.Role ?? "Admin"} Account",
                Location = new Point(20, 14),
                AutoSize = true,
                ForeColor = _emerald,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            });

            var btnLogout = new Button
            {
                Text = "Sign Out",
                Location = new Point(20, 44),
                Size = new Size(206, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = _crimsonSoft,
                ForeColor = Color.FromArgb(250, 200, 204),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderColor = _crimson;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.MouseOverBackColor = _crimson;
            btnLogout.MouseEnter += (_, _) => btnLogout.ForeColor = Color.White;
            btnLogout.MouseLeave += (_, _) => btnLogout.ForeColor = Color.FromArgb(250, 200, 204);
            btnLogout.Click += (_, _) =>
            {
                if (MessageBox.Show("Sign out of YkuratMotorShop?", "Sign Out",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    LoggedOut = true;
                    Close();
                }
            };
            pnlFooter.Controls.Add(btnLogout);

            _sidebar.Controls.Add(pnlNav);
            _sidebar.Controls.Add(pnlFooter);
            _sidebar.Controls.Add(pnlBrand);

            // 2. Top Dark Breadcrumb Bar
            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = _bgPanel
            };
            _topBar.Paint += (_, e) =>
            {
                using var pen = new Pen(_borderDark, 1);
                e.Graphics.DrawLine(pen, 0, _topBar.Height - 1, _topBar.Width, _topBar.Height - 1);
            };

            _lblBreadcrumb = new Label
            {
                Text = "Dashboard  /  Overview",
                Location = new Point(24, 18),
                AutoSize = true,
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };

            var btnRefresh = new Button
            {
                Text = "↻ Refresh",
                Dock = DockStyle.Right,
                Width = 100,
                FlatStyle = FlatStyle.Flat,
                BackColor = _bgPanel,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseOverBackColor = _bgCard;
            btnRefresh.Click += (_, _) => { if (_activeChild == null) ShowDashboard(); };

            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("ddd, MMM dd, yyyy"),
                Dock = DockStyle.Right,
                Width = 180,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 9f)
            };

            _topBar.Controls.Add(_lblBreadcrumb);
            _topBar.Controls.Add(lblDate);
            _topBar.Controls.Add(btnRefresh);

            // 3. Main Dark Content Container
            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _bgCanvas,
                Padding = new Padding(18)
            };

            Controls.Add(_contentPanel);
            Controls.Add(_topBar);
            Controls.Add(_sidebar);
        }

        private Button CreateNavButton(string text, int topY, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(16, topY),
                Size = new Size(214, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = _bgPanel,
                ForeColor = _textMuted,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = _bgCard;

            btn.Resize += (_, _) =>
            {
                using var path = CreateRoundedPath(new Rectangle(0, 0, btn.Width, btn.Height), 8);
                btn.Region = new Region(path);
            };

            btn.Click += (_, _) =>
            {
                SetActiveButton(btn);
                onClick();
            };
            return btn;
        }

        private void SetActiveButton(Button selected)
        {
            if (_activeNavBtn != null)
            {
                _activeNavBtn.BackColor = _bgPanel;
                _activeNavBtn.ForeColor = _textMuted;
            }
            _activeNavBtn = selected;
            _activeNavBtn.BackColor = _crimson;
            _activeNavBtn.ForeColor = Color.White;
        }

        private void ClearContent()
        {
            if (_activeChild != null)
            {
                _activeChild.Close();
                _activeChild.Dispose();
                _activeChild = null;
            }
            _contentPanel.Controls.Clear();
        }

        private void OpenChildForm(Form child, string breadcrumb)
        {
            ClearContent();
            _lblBreadcrumb.Text = breadcrumb;

            _activeChild = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            _contentPanel.Controls.Add(child);
            child.Show();

            if (child is not PosForm)
                ApplyDarkThemeRecursive(child);
        }

        // ==================== DARK EXECUTIVE DASHBOARD ====================
        private void ShowDashboard()
        {
            ClearContent();
            _lblBreadcrumb.Text = "Dashboard  /  Overview";

            // Main 2-Column Layout: Left Analytics (74%) + Right Notifications/Top Sales (26%)
            var outer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = _bgCanvas
            };
            outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 73));
            outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27));

            // ---- LEFT COLUMN: Title + 4 KPI Cards + Crimson Line Chart + Recent Sales ----
            var leftGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(0, 0, 14, 0),
                BackColor = _bgCanvas
            };
            leftGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            leftGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 152));
            leftGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            leftGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 48));

            leftGrid.Controls.Add(new Label
            {
                Text = "Dashboard",
                Dock = DockStyle.Fill,
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 17f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Row 1: 4 Dark KPI Cards
            var kpiRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 6, 0, 12)
            };
            for (int i = 0; i < 4; i++)
                kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            decimal totalSalesAmt = SafeDecimal("SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales");
            decimal todaySalesAmt = SafeDecimal("SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)");
            int totalProducts = SafeInt("SELECT COUNT(*) FROM dbo.Products WHERE IsActive = 1");
            int lowStockCount = SafeInt("SELECT COUNT(*) FROM dbo.vw_LowStock");
            int totalOrders = SafeInt("SELECT COUNT(*) FROM dbo.Sales");
            int stockHealthPct = totalProducts > 0
                ? Math.Clamp((int)Math.Round((totalProducts - lowStockCount) * 100.0 / totalProducts), 0, 100)
                : 100;

            kpiRow.Controls.Add(CreateSparklineKpiCard("Total Sales", $"₱{totalSalesAmt:N0}", $"↗ {totalOrders} completed receipts", new[] { 12, 24, 18, 32, 29, 44, 52 }), 0, 0);
            kpiRow.Controls.Add(CreateSparklineKpiCard("Today's Revenue", $"₱{todaySalesAmt:N0}", "↗ Live POS counter total", new[] { 15, 22, 30, 26, 40, 38, 48 }), 1, 0);
            kpiRow.Controls.Add(CreateGaugeKpiCard("Stock Health", stockHealthPct, $"{totalProducts - lowStockCount}/{totalProducts} healthy"), 2, 0);
            kpiRow.Controls.Add(CreateSparklineKpiCard("Active Products", totalProducts.ToString(), $"{lowStockCount} low-stock alerts", new[] { 20, 25, 28, 30, 34, 38, 42 }), 3, 0);

            // Row 2: Crimson Sales Overview Chart (Last 7 Days)
            var chartCard = CreateSalesChartCard();

            // Row 3: Recent POS Transactions Dark Table
            DataTable recentSales = SafeTable(@"
                SELECT TOP 8
                    CONCAT('SALE-', RIGHT('00000' + CAST(s.SaleId AS VARCHAR(10)), 5)) AS Receipt,
                    ISNULL(c.FullName, 'Walk-In Customer') AS Customer,
                    s.PaymentMethod AS Payment,
                    s.TotalAmount AS Total,
                    FORMAT(s.SaleDate, 'MMM dd, hh:mm tt') AS Time
                FROM dbo.Sales s
                LEFT JOIN dbo.Customers c ON c.CustomerId = s.CustomerId
                ORDER BY s.SaleDate DESC");

            var recentCard = CreateDarkTableCard("Recent POS Sales", recentSales, "Total");

            leftGrid.Controls.Add(kpiRow, 0, 1);
            leftGrid.Controls.Add(chartCard, 0, 2);
            leftGrid.Controls.Add(recentCard, 0, 3);

            // ---- RIGHT COLUMN: Notifications + Top Performing Products + Quick POS Button ----
            var rightPanel = BuildRightInsightsPanel();

            outer.Controls.Add(leftGrid, 0, 0);
            outer.Controls.Add(rightPanel, 1, 0);
            _contentPanel.Controls.Add(outer);
        }

        private Panel CreateSparklineKpiCard(string title, string value, string delta, int[] sparkPoints)
        {
            var card = CreateDarkCardPanel(new Padding(0, 0, 10, 0));
            card.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Mini crimson sparkline along the bottom
                if (sparkPoints.Length > 1)
                {
                    int left = 14, right = card.Width - 14;
                    int bottom = card.Height - 10, top = card.Height - 36;
                    int maxV = Math.Max(1, sparkPoints.Max());
                    var pts = new PointF[sparkPoints.Length];
                    for (int i = 0; i < sparkPoints.Length; i++)
                    {
                        float x = left + (right - left) * i / (float)(sparkPoints.Length - 1);
                        float y = bottom - (bottom - top) * (sparkPoints[i] / (float)maxV);
                        pts[i] = new PointF(x, y);
                    }
                    using var pen = new Pen(Color.FromArgb(185, _crimson), 1.8f);
                    g.DrawCurve(pen, pts, 0.4f);
                }
            };

            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(16, 14),
                AutoSize = true,
                ForeColor = _textMuted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            });

            card.Controls.Add(new Label
            {
                Text = value,
                Location = new Point(14, 40),
                AutoSize = true,
                ForeColor = _textPrimary,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 21f, FontStyle.Bold)
            });

            card.Controls.Add(new Label
            {
                Text = delta,
                Location = new Point(16, 84),
                AutoSize = true,
                ForeColor = _emerald,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold)
            });

            return card;
        }

        private Panel CreateGaugeKpiCard(string title, int percent, string subtitle)
        {
            var card = CreateDarkCardPanel(new Padding(0, 0, 10, 0));
            card.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                int ringSize = 68;
                var rect = new Rectangle(card.Width - ringSize - 18, 44, ringSize, ringSize);

                using (var trackPen = new Pen(Color.FromArgb(46, 38, 42), 7f))
                    g.DrawEllipse(trackPen, rect);

                float sweep = 360f * (percent / 100f);
                using (var arcPen = new Pen(_crimson, 7f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawArc(arcPen, rect, -90, sweep);

                TextRenderer.DrawText(g, "✓", new Font("Segoe UI", 14, FontStyle.Bold),
                    rect, _crimson, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(16, 14),
                AutoSize = true,
                ForeColor = _textMuted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            });

            card.Controls.Add(new Label
            {
                Text = $"{percent}%",
                Location = new Point(14, 42),
                AutoSize = true,
                ForeColor = _textPrimary,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 22f, FontStyle.Bold)
            });

            card.Controls.Add(new Label
            {
                Text = subtitle,
                Location = new Point(16, 86),
                AutoSize = true,
                ForeColor = _textMuted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.2f)
            });

            return card;
        }

        private Panel CreateSalesChartCard()
        {
            // Fetch last 7 days revenue from dbo.Sales
            var dayLabels = new string[7];
            var dayValues = new decimal[7];
            var map = new Dictionary<DateTime, decimal>();

            DataTable dt = SafeTable(@"
                SELECT CAST(SaleDate AS DATE) AS SaleDay, ISNULL(SUM(TotalAmount), 0) AS Total
                FROM dbo.Sales
                WHERE SaleDate >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                GROUP BY CAST(SaleDate AS DATE)");

            foreach (DataRow r in dt.Rows)
                map[Convert.ToDateTime(r["SaleDay"]).Date] = Convert.ToDecimal(r["Total"]);

            for (int i = 0; i < 7; i++)
            {
                DateTime d = DateTime.Today.AddDays(-(6 - i));
                dayLabels[i] = d.ToString("ddd");
                dayValues[i] = map.TryGetValue(d, out decimal v) ? v : 0m;
            }

            var card = CreateDarkCardPanel(new Padding(0, 0, 0, 12));
            card.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                TextRenderer.DrawText(g, "Sales Overview", new Font("Segoe UI", 12, FontStyle.Bold),
                    new Point(18, 14), _textPrimary);
                TextRenderer.DrawText(g, "● Last 7 Days Revenue", new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    new Point(card.Width - 165, 18), _crimson);

                int padL = 62, padR = 26, padT = 54, padB = 34;
                int plotW = Math.Max(120, card.Width - padL - padR);
                int plotH = Math.Max(80, card.Height - padT - padB);

                decimal maxVal = Math.Max(500m, dayValues.Max() * 1.2m);

                // Horizontal faint grid lines + Y-axis labels
                using (var gridPen = new Pen(Color.FromArgb(36, 30, 33), 1))
                using (var axisFont = new Font("Segoe UI", 8f))
                {
                    for (int step = 0; step <= 3; step++)
                    {
                        float y = padT + plotH * (step / 3f);
                        g.DrawLine(gridPen, padL, y, padL + plotW, y);
                        decimal labelVal = maxVal * (1 - step / 3m);
                        TextRenderer.DrawText(g, $"₱{labelVal:N0}", axisFont,
                            new Rectangle(6, (int)y - 8, 52, 16), _textMuted, TextFormatFlags.Right);
                    }
                }

                // Plot points
                var pts = new PointF[7];
                for (int i = 0; i < 7; i++)
                {
                    float x = padL + plotW * (i / 6f);
                    float ratio = (float)(dayValues[i] / maxVal);
                    float y = padT + plotH - (plotH * ratio);
                    pts[i] = new PointF(x, y);

                    TextRenderer.DrawText(g, dayLabels[i], new Font("Segoe UI", 8.5f),
                        new Rectangle((int)x - 20, padT + plotH + 8, 40, 18),
                        _textMuted, TextFormatFlags.HorizontalCenter);
                }

                // Crimson soft vertical gradient fill under curve
                using (var fillPath = new GraphicsPath())
                {
                    fillPath.AddCurve(pts, 0.35f);
                    fillPath.AddLine(pts[^1].X, padT + plotH, pts[0].X, padT + plotH);
                    fillPath.CloseFigure();

                    using var fillBrush = new LinearGradientBrush(
                        new Rectangle(padL, padT, plotW, plotH + 1),
                        Color.FromArgb(90, _crimson), Color.FromArgb(4, _crimson), 90f);
                    g.FillPath(fillBrush, fillPath);
                }

                // Crimson curve line + glowing dots
                using (var linePen = new Pen(_crimson, 2.5f))
                    g.DrawCurve(linePen, pts, 0.35f);

                using (var dotBrush = new SolidBrush(Color.White))
                using (var ringPen = new Pen(_crimson, 2.2f))
                {
                    foreach (var pt in pts)
                    {
                        g.FillEllipse(dotBrush, pt.X - 3.5f, pt.Y - 3.5f, 7, 7);
                        g.DrawEllipse(ringPen, pt.X - 3.5f, pt.Y - 3.5f, 7, 7);
                    }
                }
            };

            return card;
        }

        private Panel CreateDarkTableCard(string title, DataTable data, string? currencyCol)
        {
            var card = CreateDarkCardPanel(Padding.Empty);
            card.Padding = new Padding(16, 14, 16, 14);

            var lbl = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 32,
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold)
            };

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = data,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = _bgCard,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = _borderDark,
                EnableHeadersVisualStyles = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 36
            };
            dgv.RowTemplate.Height = 34;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _bgPanel;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = _bgPanel;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _textMuted;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = _bgCard;
            dgv.DefaultCellStyle.ForeColor = _textPrimary;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.SelectionBackColor = _crimsonSoft;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(28, 23, 25);

            if (currencyCol != null && dgv.Columns.Contains(currencyCol))
                dgv.Columns[currencyCol]!.DefaultCellStyle.Format = "₱#,##0.00";

            card.Controls.Add(dgv);
            card.Controls.Add(lbl);
            return card;
        }

        private Panel BuildRightInsightsPanel()
        {
            var panel = CreateDarkCardPanel(Padding.Empty);
            panel.BackColor = _bgPanel;
            panel.Padding = new Padding(16);

            // Bottom Quick Action Button
            var btnQuickPos = new Button
            {
                Text = "+  New POS Sale  →",
                Dock = DockStyle.Bottom,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = _crimson,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnQuickPos.FlatAppearance.BorderSize = 0;
            btnQuickPos.Click += (_, _) =>
            {
                SetActiveButton(_btnPosNav);
                OpenChildForm(new PosForm(), "Dashboard  /  POS & Checkout");
            };

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = _bgPanel
            };

            int y = 4;

            // Section 1: Notifications (Live Low Stock Alerts)
            scroll.Controls.Add(new Label
            {
                Text = "Notifications",
                Location = new Point(0, y),
                AutoSize = true,
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold)
            });
            y += 34;

            DataTable lowStock = SafeTable("SELECT TOP 4 ProductName, StockQty, ReorderLevel FROM dbo.vw_LowStock ORDER BY StockQty ASC");
            if (lowStock.Rows.Count == 0)
            {
                scroll.Controls.Add(CreateNotificationItem("✓", Color.FromArgb(22, 163, 74),
                    "All stock levels healthy", "No items below reorder level", y));
                y += 58;
            }
            else
            {
                foreach (DataRow r in lowStock.Rows)
                {
                    scroll.Controls.Add(CreateNotificationItem("!", _crimson,
                        $"{r["ProductName"]} running low",
                        $"Only {r["StockQty"]} left (reorder at {r["ReorderLevel"]})", y));
                    y += 58;
                }
            }

            y += 16;

            // Section 2: Top Performing Products
            scroll.Controls.Add(new Label
            {
                Text = "Top Selling Products",
                Location = new Point(0, y),
                AutoSize = true,
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold)
            });
            y += 34;

            DataTable topItems = SafeTable(@"
                SELECT TOP 4 p.ProductName, SUM(si.Quantity) AS QtySold, SUM(si.LineTotal) AS Revenue
                FROM dbo.SaleItems si
                JOIN dbo.Products p ON p.ProductId = si.ProductId
                GROUP BY p.ProductName
                ORDER BY Revenue DESC");

            if (topItems.Rows.Count == 0)
            {
                scroll.Controls.Add(new Label
                {
                    Text = "Complete a POS sale to see\ntop-performing parts here.",
                    Location = new Point(2, y),
                    Size = new Size(250, 44),
                    ForeColor = _textMuted,
                    Font = new Font("Segoe UI", 9.5f)
                });
            }
            else
            {
                int rank = 1;
                foreach (DataRow r in topItems.Rows)
                {
                    string name = r["ProductName"].ToString() ?? "";
                    int qty = Convert.ToInt32(r["QtySold"]);
                    decimal rev = Convert.ToDecimal(r["Revenue"]);

                    scroll.Controls.Add(CreateNotificationItem($"#{rank}", Color.FromArgb(46, 26, 30),
                        name, $"₱{rev:N2}  •  {qty} sold", y));
                    y += 58;
                    rank++;
                }
            }

            panel.Controls.Add(scroll);
            panel.Controls.Add(btnQuickPos);
            return panel;
        }

        private Panel CreateNotificationItem(string icon, Color badgeColor, string title, string subtitle, int y)
        {
            var row = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(275, 50),
                BackColor = _bgCard
            };
            row.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var circle = new Rectangle(10, 9, 32, 32);
                using (var b = new SolidBrush(badgeColor))
                    g.FillEllipse(b, circle);
                TextRenderer.DrawText(g, icon, new Font("Segoe UI", 9f, FontStyle.Bold),
                    circle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            row.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(50, 7),
                Size = new Size(218, 20),
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            });

            row.Controls.Add(new Label
            {
                Text = subtitle,
                Location = new Point(50, 27),
                Size = new Size(218, 18),
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 8.2f)
            });

            return row;
        }

        private Panel CreateDarkCardPanel(Padding margin)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                BackColor = _bgCard
            };
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(_borderDark, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        /// <summary>
        /// Applies cohesive Dark Obsidian + Crimson styling to ProductsForm & CustomersForm
        /// WITHOUT modifying Dock/Anchor layout.
        /// </summary>
        private void ApplyDarkThemeRecursive(Control parent)
        {
            parent.BackColor = _bgCanvas;

            foreach (Control c in parent.Controls)
            {
                if (c is Panel pnl)
                {
                    pnl.BackColor = _bgPanel;
                }
                else if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor = _bgCard;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    dgv.GridColor = _borderDark;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.RowHeadersVisible = false;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.ColumnHeadersHeight = 42;
                    dgv.RowTemplate.Height = 38;

                    dgv.ColumnHeadersDefaultCellStyle.BackColor = _bgPanel;
                    dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = _bgPanel;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = _textMuted;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

                    dgv.DefaultCellStyle.BackColor = _bgCard;
                    dgv.DefaultCellStyle.ForeColor = _textPrimary;
                    dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
                    dgv.DefaultCellStyle.SelectionBackColor = _crimson;
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(28, 23, 25);
                }
                else if (c is TextBox tb)
                {
                    tb.BackColor = _bgInput;
                    tb.ForeColor = _textPrimary;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.Font = new Font("Segoe UI", 10f);
                }
                else if (c is ComboBox cb)
                {
                    cb.BackColor = _bgInput;
                    cb.ForeColor = _textPrimary;
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.Font = new Font("Segoe UI", 10f);
                }
                else if (c is Label lbl)
                {
                    lbl.ForeColor = _textMuted;
                    lbl.BackColor = Color.Transparent;
                    lbl.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                }
                else if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;

                    string t = btn.Text.Trim().ToLowerInvariant();
                    if (t.Contains("add") || t.Contains("save") || t.Contains("checkout"))
                    {
                        btn.BackColor = _crimson;
                        btn.ForeColor = Color.White;
                    }
                    else if (t.Contains("update") || t.Contains("edit"))
                    {
                        btn.BackColor = Color.FromArgb(52, 44, 48);
                        btn.ForeColor = Color.White;
                    }
                    else if (t.Contains("delete") || t.Contains("void"))
                    {
                        btn.BackColor = Color.FromArgb(140, 22, 30);
                        btn.ForeColor = Color.White;
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(38, 32, 35);
                        btn.ForeColor = _textPrimary;
                    }
                }

                if (c.HasChildren)
                    ApplyDarkThemeRecursive(c);
            }
        }

        private static int SafeInt(string sql)
        {
            try
            {
                object val = DbHelper.Scalar(sql);
                return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
            }
            catch { return 0; }
        }

        private static decimal SafeDecimal(string sql)
        {
            try
            {
                object val = DbHelper.Scalar(sql);
                return val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
            }
            catch { return 0m; }
        }

        private static DataTable SafeTable(string sql)
        {
            try { return DbHelper.GetTable(sql); }
            catch { return new DataTable(); }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _logoImage?.Dispose();
                _activeChild?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
=======
    /// <summary>Main window with a menu. Each screen opens as a child window.</summary>
    public class MainForm : Form
    {
        private readonly MenuStrip menu = new MenuStrip();

        public MainForm()
        {
            Text = "YkuratMotorShop - " + Session.FullName + " (" + Session.Role + ")";
            WindowState = FormWindowState.Maximized;
            IsMdiContainer = true;

            var miProducts = new ToolStripMenuItem("Products");
            miProducts.Click += (s, e) => ShowChild<ProductsForm>();
            miProducts.Enabled = Session.IsAdmin; // Admin only

            var miCustomers = new ToolStripMenuItem("Customers");
            miCustomers.Click += (s, e) => ShowChild<CustomersForm>();

            var miPos = new ToolStripMenuItem("POS / Sales");
            miPos.Click += (s, e) => MessageBox.Show("POS screen: coming soon.");

            var miExit = new ToolStripMenuItem("Logout / Exit");
            miExit.Click += (s, e) => Close();

            menu.Items.AddRange(new ToolStripItem[] { miPos, miProducts, miCustomers, miExit });
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        /// <summary>Opens a screen once; if already open, just brings it forward.</summary>
        private void ShowChild<CustomerForm>() where CustomerForm : Form, new()
        {
            foreach (Form f in MdiChildren)
            {
                if (f is CustomerForm) { f.Activate(); return; }
            }
            var child = new CustomerForm();
            child.MdiParent = this;
            child.Show();
        }
    }
}
>>>>>>> 7f7f7a052315859f3b95432733e128ad3ccc0346
