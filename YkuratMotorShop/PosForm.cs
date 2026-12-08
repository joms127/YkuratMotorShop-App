using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace YkuratMotorShop
{
    public class PosForm : Form
    {
        private sealed class CartItem
        {
            public int ProductId { get; set; }
            public string SKU { get; set; } = "";
            public string ProductName { get; set; } = "";
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public int AvailableStock { get; set; }
            public decimal LineTotal => UnitPrice * Quantity;
        }

        private sealed class LookupItem
        {
            public int? Id { get; set; }
            public string Name { get; set; } = "";
            public override string ToString() => Name;
        }

        // Dark Obsidian + Crimson Palette (matches your Dashboard)
        private readonly Color _bgCanvas = Color.FromArgb(13, 11, 12);
        private readonly Color _bgPanel = Color.FromArgb(18, 15, 16);
        private readonly Color _bgCard = Color.FromArgb(24, 20, 22);
        private readonly Color _bgInput = Color.FromArgb(32, 26, 28);
        private readonly Color _borderDark = Color.FromArgb(46, 36, 40);
        private readonly Color _crimson = Color.FromArgb(217, 30, 42);
        private readonly Color _textPrimary = Color.FromArgb(245, 245, 247);
        private readonly Color _textMuted = Color.FromArgb(158, 152, 158);
        private readonly Color _emerald = Color.FromArgb(74, 222, 128);

        private readonly List<CartItem> _cart = new();

        // Left: Product Catalog controls
        private TextBox _txtSearch = null!;
        private ComboBox _cboCategory = null!;
        private NumericUpDown _numQty = null!;
        private DataGridView _dgvProducts = null!;

        // Right: Cart & Checkout controls
        private ComboBox _cboCustomer = null!;
        private DataGridView _dgvCart = null!;
        private Label _lblSubtotal = null!;
        private TextBox _txtDiscount = null!;
        private Label _lblTotal = null!;
        private ComboBox _cboPayment = null!;
        private TextBox _txtAmountPaid = null!;
        private Label _lblChange = null!;

        public PosForm()
        {
            Text = "Point of Sale";
            AutoScaleMode = AutoScaleMode.None;
            BackColor = _bgCanvas;
            DoubleBuffered = true;

            BuildUI();
            LoadCategories();
            LoadCustomers();
            LoadProducts();
            RefreshCartGrid();
        }

        private void BuildUI()
        {
            // Responsive 2-column layout (58% Catalog / 42% Active Sale Cart)
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = _bgCanvas
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

            var leftCard = CreateDarkCard(new Padding(0, 0, 12, 0));
            var rightCard = CreateDarkCard(Padding.Empty);

            BuildProductPanel(leftCard);
            BuildCheckoutPanel(rightCard);

            mainLayout.Controls.Add(leftCard, 0, 0);
            mainLayout.Controls.Add(rightCard, 1, 0);
            Controls.Add(mainLayout);
        }

        private Panel CreateDarkCard(Padding margin)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                Padding = new Padding(16),
                BackColor = _bgCard
            };
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(_borderDark, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        private void BuildProductPanel(Panel parent)
        {
            var topArea = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 86,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = _bgCard
            };
            topArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            topArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

            topArea.Controls.Add(new Label
            {
                Text = "Product Catalog  •  Double-click an item to add",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = _textPrimary
            }, 0, 0);

            var filterRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Padding = new Padding(0, 4, 0, 4),
                BackColor = _bgCard
            };
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68));
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));

            _txtSearch = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 8, 4),
                BackColor = _bgInput,
                ForeColor = _textPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f),
                PlaceholderText = "Search SKU, name, brand..."
            };
            _txtSearch.TextChanged += (_, _) => LoadProducts();

            _cboCategory = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 8, 4),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = _bgInput,
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 10f)
            };
            _cboCategory.SelectedIndexChanged += (_, _) => LoadProducts();

            var lblQty = new Label
            {
                Text = "Qty:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _numQty = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 4, 8, 4),
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                BackColor = _bgInput,
                ForeColor = _textPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f)
            };

            var btnAdd = CreateButton("+ Add to Cart", _crimson, Color.White);
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0, 2, 0, 2);
            btnAdd.Click += (_, _) => AddSelectedProductToCart();

            filterRow.Controls.Add(_txtSearch, 0, 0);
            filterRow.Controls.Add(_cboCategory, 1, 0);
            filterRow.Controls.Add(lblQty, 2, 0);
            filterRow.Controls.Add(_numQty, 3, 0);
            filterRow.Controls.Add(btnAdd, 4, 0);

            topArea.Controls.Add(filterRow, 0, 1);

            _dgvProducts = CreateStyledGrid();
            _dgvProducts.Dock = DockStyle.Fill;
            _dgvProducts.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) AddSelectedProductToCart();
            };

            parent.Controls.Add(_dgvProducts);
            parent.Controls.Add(topArea);
        }

        private void BuildCheckoutPanel(Panel parent)
        {
            // 1. Top Cart Header + Customer + Remove/Clear (Responsive — Never Clips!)
            var topCart = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 114,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = _bgCard
            };
            topCart.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            topCart.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            topCart.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

            topCart.Controls.Add(new Label
            {
                Text = "Active Sale Cart",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = _textPrimary
            }, 0, 0);

            // Row 1: Customer selector (full width)
            var custRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = _bgCard
            };
            custRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82));
            custRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            custRow.Controls.Add(new Label
            {
                Text = "Customer:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            }, 0, 0);

            _cboCustomer = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 5, 0, 5),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = _bgInput,
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 9.5f)
            };
            custRow.Controls.Add(_cboCustomer, 1, 0);
            topCart.Controls.Add(custRow, 0, 1);

            // Row 2: Remove Selected & Clear Cart buttons (50% / 50% — full text visible!)
            var btnRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 2, 0, 6),
                BackColor = _bgCard
            };
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            var btnRemove = CreateButton("Remove Selected", Color.FromArgb(140, 22, 30), Color.White);
            btnRemove.Dock = DockStyle.Fill;
            btnRemove.Margin = new Padding(0, 0, 6, 0);
            btnRemove.Click += (_, _) => RemoveSelectedCartItem();

            var btnClear = CreateButton("Clear Cart", Color.FromArgb(44, 36, 40), _textPrimary);
            btnClear.Dock = DockStyle.Fill;
            btnClear.Margin = new Padding(6, 0, 0, 0);
            btnClear.Click += (_, _) =>
            {
                _cart.Clear();
                RefreshCartGrid();
            };

            btnRow.Controls.Add(btnRemove, 0, 0);
            btnRow.Controls.Add(btnClear, 1, 0);
            topCart.Controls.Add(btnRow, 0, 2);

            // 2. Bottom Checkout Summary Box (Responsive TableLayout — Never Overlaps!)
            var pnlPay = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 292,
                BackColor = _bgPanel,
                Padding = new Padding(14)
            };
            pnlPay.Paint += (_, e) =>
            {
                using var pen = new Pen(_borderDark, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlPay.Width - 1, pnlPay.Height - 1);
            };

            var payGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                BackColor = _bgPanel
            };
            payGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            payGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            payGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); // Subtotal
            payGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Discount
            payGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); // TOTAL DUE
            payGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Payment Method
            payGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Amount Paid
            payGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Change

            // Row 0: Subtotal
            payGrid.Controls.Add(MakePayLabel("Subtotal:", 9.5f, _textMuted), 0, 0);
            _lblSubtotal = MakeValueLabel("₱0.00", 10.5f, _textPrimary);
            payGrid.Controls.Add(_lblSubtotal, 1, 0);

            // Row 1: Discount
            payGrid.Controls.Add(MakePayLabel("Discount (₱):", 9.5f, _textMuted), 0, 1);
            _txtDiscount = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 3, 0, 3),
                Text = "0.00",
                TextAlign = HorizontalAlignment.Right,
                BackColor = _bgInput,
                ForeColor = _textPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f)
            };
            _txtDiscount.TextChanged += (_, _) => UpdateTotals();
            payGrid.Controls.Add(_txtDiscount, 1, 1);

            // Row 2: TOTAL DUE
            payGrid.Controls.Add(MakePayLabel("TOTAL DUE:", 11.5f, _textPrimary), 0, 2);
            _lblTotal = MakeValueLabel("₱0.00", 16f, _crimson);
            payGrid.Controls.Add(_lblTotal, 1, 2);

            // Row 3: Payment Method
            payGrid.Controls.Add(MakePayLabel("Payment Method:", 9.5f, _textMuted), 0, 3);
            _cboPayment = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 3, 0, 3),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = _bgInput,
                ForeColor = _textPrimary,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cboPayment.Items.AddRange(new object[] { "Cash", "GCash", "Card" });
            _cboPayment.SelectedIndex = 0;
            _cboPayment.SelectedIndexChanged += (_, _) =>
            {
                if (_cboPayment.SelectedItem?.ToString() != "Cash")
                    _txtAmountPaid.Text = GetTotalDue().ToString("0.00", CultureInfo.InvariantCulture);
                UpdateTotals();
            };
            payGrid.Controls.Add(_cboPayment, 1, 3);

            // Row 4: Amount Paid
            payGrid.Controls.Add(MakePayLabel("Amount Paid (₱):", 9.5f, _textMuted), 0, 4);
            _txtAmountPaid = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 3, 0, 3),
                Text = "0.00",
                TextAlign = HorizontalAlignment.Right,
                BackColor = _bgInput,
                ForeColor = _textPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            _txtAmountPaid.TextChanged += (_, _) => UpdateTotals();
            payGrid.Controls.Add(_txtAmountPaid, 1, 4);

            // Row 5: Change
            payGrid.Controls.Add(MakePayLabel("Change:", 10f, _textMuted), 0, 5);
            _lblChange = MakeValueLabel("₱0.00", 12f, _emerald);
            payGrid.Controls.Add(_lblChange, 1, 5);

            // Checkout Button docked cleanly below the grid (&& renders as &)
            var btnCheckout = CreateButton("COMPLETE SALE && RECEIPT", _crimson, Color.White);
            btnCheckout.Dock = DockStyle.Bottom;
            btnCheckout.Height = 46;
            btnCheckout.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            btnCheckout.Click += (_, _) => CompleteSaleTransaction();

            pnlPay.Controls.Add(payGrid);
            pnlPay.Controls.Add(btnCheckout);

            // 3. Cart Grid (fills the middle area cleanly)
            _dgvCart = CreateStyledGrid();
            _dgvCart.Dock = DockStyle.Fill;

            parent.Controls.Add(_dgvCart);
            parent.Controls.Add(topCart);
            parent.Controls.Add(pnlPay);
        }

        private static Label MakePayLabel(string text, float size, Color color) => new()
        {
            Text = text,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = color,
            Font = new Font("Segoe UI", size, FontStyle.Bold)
        };

        private static Label MakeValueLabel(string text, float size, Color color) => new()
        {
            Text = text,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = color,
            Font = new Font("Segoe UI", size, FontStyle.Bold)
        };

        private DataGridView CreateStyledGrid()
        {
            var dgv = new DataGridView
            {
                BackgroundColor = _bgCard,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = _borderDark,
                EnableHeadersVisualStyles = false,
                RowHeadersVisible = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 38
            };
            dgv.RowTemplate.Height = 36;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _bgPanel;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = _bgPanel;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _textMuted;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = _bgCard;
            dgv.DefaultCellStyle.ForeColor = _textPrimary;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.SelectionBackColor = _crimson;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(28, 23, 25);
            return dgv;
        }

        private static Button CreateButton(string text, Color bg, Color fg)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = fg,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadCategories()
        {
            _cboCategory.Items.Clear();
            _cboCategory.Items.Add(new LookupItem { Id = null, Name = "All Categories" });

            DataTable dt = DbHelper.GetTable("SELECT CategoryId, CategoryName FROM dbo.Categories ORDER BY CategoryName");
            foreach (DataRow row in dt.Rows)
            {
                _cboCategory.Items.Add(new LookupItem
                {
                    Id = Convert.ToInt32(row["CategoryId"]),
                    Name = row["CategoryName"].ToString() ?? ""
                });
            }
            _cboCategory.SelectedIndex = 0;
        }

        private void LoadCustomers()
        {
            _cboCustomer.Items.Clear();
            _cboCustomer.Items.Add(new LookupItem { Id = null, Name = "Walk-In Customer" });

            DataTable dt = DbHelper.GetTable("SELECT CustomerId, FullName, PlateNo FROM dbo.Customers ORDER BY FullName");
            foreach (DataRow row in dt.Rows)
            {
                string plate = row["PlateNo"]?.ToString() ?? "";
                string display = string.IsNullOrWhiteSpace(plate)
                    ? row["FullName"].ToString()!
                    : $"{row["FullName"]} ({plate})";

                _cboCustomer.Items.Add(new LookupItem
                {
                    Id = Convert.ToInt32(row["CustomerId"]),
                    Name = display
                });
            }
            _cboCustomer.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            string search = _txtSearch.Text.Trim();
            int? catId = (_cboCategory.SelectedItem as LookupItem)?.Id;

            string sql = @"
                SELECT p.ProductId, p.SKU, p.ProductName, p.Brand, p.UnitPrice, p.StockQty
                FROM dbo.Products p
                WHERE p.IsActive = 1
                  AND (@catId IS NULL OR p.CategoryId = @catId)
                  AND (@search = '' OR p.SKU LIKE @like OR p.ProductName LIKE @like OR ISNULL(p.Brand, '') LIKE @like)
                ORDER BY p.ProductName";

            DataTable dt = DbHelper.GetTable(sql,
                new SqlParameter("@catId", (object?)catId ?? DBNull.Value),
                new SqlParameter("@search", search),
                new SqlParameter("@like", $"%{search}%"));

            _dgvProducts.DataSource = dt;

            if (_dgvProducts.Columns.Contains("ProductId"))
                _dgvProducts.Columns["ProductId"]!.Visible = false;
            if (_dgvProducts.Columns.Contains("UnitPrice"))
            {
                _dgvProducts.Columns["UnitPrice"]!.HeaderText = "Price (₱)";
                _dgvProducts.Columns["UnitPrice"]!.DefaultCellStyle.Format = "N2";
            }
            if (_dgvProducts.Columns.Contains("StockQty"))
                _dgvProducts.Columns["StockQty"]!.HeaderText = "Stock";
        }

        private void AddSelectedProductToCart()
        {
            if (_dgvProducts.CurrentRow == null) return;

            int productId = Convert.ToInt32(_dgvProducts.CurrentRow.Cells["ProductId"].Value);
            string sku = _dgvProducts.CurrentRow.Cells["SKU"].Value?.ToString() ?? "";
            string name = _dgvProducts.CurrentRow.Cells["ProductName"].Value?.ToString() ?? "";
            decimal price = Convert.ToDecimal(_dgvProducts.CurrentRow.Cells["UnitPrice"].Value);
            int stock = Convert.ToInt32(_dgvProducts.CurrentRow.Cells["StockQty"].Value);
            int addQty = (int)_numQty.Value;

            if (stock <= 0)
            {
                MessageBox.Show($"{name} is out of stock.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = _cart.FirstOrDefault(x => x.ProductId == productId);
            int newTotalQty = (existing?.Quantity ?? 0) + addQty;

            if (newTotalQty > stock)
            {
                MessageBox.Show($"Only {stock} left in stock for {name}.", "Insufficient Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
            {
                existing.Quantity = newTotalQty;
            }
            else
            {
                _cart.Add(new CartItem
                {
                    ProductId = productId,
                    SKU = sku,
                    ProductName = name,
                    UnitPrice = price,
                    Quantity = addQty,
                    AvailableStock = stock
                });
            }

            _numQty.Value = 1;
            RefreshCartGrid();
        }

        private void RemoveSelectedCartItem()
        {
            if (_dgvCart.CurrentRow == null || _dgvCart.CurrentRow.Index < 0) return;
            int idx = _dgvCart.CurrentRow.Index;
            if (idx < _cart.Count)
            {
                _cart.RemoveAt(idx);
                RefreshCartGrid();
            }
        }

        private void RefreshCartGrid()
        {
            var table = new DataTable();
            table.Columns.Add("Item", typeof(string));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("Qty", typeof(int));
            table.Columns.Add("Total", typeof(decimal));

            foreach (var item in _cart)
                table.Rows.Add(item.ProductName, item.UnitPrice, item.Quantity, item.LineTotal);

            _dgvCart.DataSource = table;

            if (_dgvCart.Columns.Contains("Price"))
                _dgvCart.Columns["Price"]!.DefaultCellStyle.Format = "N2";
            if (_dgvCart.Columns.Contains("Total"))
                _dgvCart.Columns["Total"]!.DefaultCellStyle.Format = "N2";

            UpdateTotals();
        }

        private decimal GetSubtotal() => _cart.Sum(i => i.LineTotal);

        private decimal GetDiscount()
        {
            decimal.TryParse(_txtDiscount.Text.Trim(), out decimal d);
            return Math.Max(0, d);
        }

        private decimal GetTotalDue() => Math.Max(0, GetSubtotal() - GetDiscount());

        private void UpdateTotals()
        {
            decimal subtotal = GetSubtotal();
            decimal total = GetTotalDue();
            decimal.TryParse(_txtAmountPaid.Text.Trim(), out decimal paid);
            decimal change = Math.Max(0, paid - total);

            _lblSubtotal.Text = $"₱{subtotal:N2}";
            _lblTotal.Text = $"₱{total:N2}";
            _lblChange.Text = $"₱{change:N2}";
        }

        private void CompleteSaleTransaction()
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Cart is empty. Add at least one item first.", "POS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = GetSubtotal();
            decimal discount = GetDiscount();
            if (discount > subtotal)
            {
                MessageBox.Show("Discount cannot exceed the subtotal.", "Invalid Discount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalAmount = GetTotalDue();
            if (!decimal.TryParse(_txtAmountPaid.Text.Trim(), out decimal amountPaid) || amountPaid < totalAmount)
            {
                MessageBox.Show($"Amount paid must be at least ₱{totalAmount:N2}.", "Insufficient Payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtAmountPaid.Focus();
                return;
            }

            decimal changeAmount = amountPaid - totalAmount;
            string paymentMethod = _cboPayment.SelectedItem?.ToString() ?? "Cash";
            var selectedCustomer = _cboCustomer.SelectedItem as LookupItem;
            int? customerId = selectedCustomer?.Id;
            string customerName = selectedCustomer?.Name ?? "Walk-In Customer";

            int newSaleId = 0;

            using var conn = DbHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                using (var cmdSale = new SqlCommand(@"
                    INSERT INTO dbo.Sales (CustomerId, UserId, Discount, TotalAmount, AmountPaid, ChangeAmount, PaymentMethod)
                    OUTPUT INSERTED.SaleId
                    VALUES (@CustomerId, @UserId, @Discount, @TotalAmount, @AmountPaid, @ChangeAmount, @PaymentMethod);", conn, tx))
                {
                    cmdSale.Parameters.AddWithValue("@CustomerId", (object?)customerId ?? DBNull.Value);
                    cmdSale.Parameters.AddWithValue("@UserId", Session.UserId > 0 ? Session.UserId : 1);
                    cmdSale.Parameters.AddWithValue("@Discount", discount);
                    cmdSale.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    cmdSale.Parameters.AddWithValue("@AmountPaid", amountPaid);
                    cmdSale.Parameters.AddWithValue("@ChangeAmount", changeAmount);
                    cmdSale.Parameters.AddWithValue("@PaymentMethod", paymentMethod);

                    newSaleId = Convert.ToInt32(cmdSale.ExecuteScalar());
                }

                foreach (var item in _cart)
                {
                    using (var cmdStock = new SqlCommand(@"
                        UPDATE dbo.Products
                        SET StockQty = StockQty - @Qty
                        WHERE ProductId = @ProductId AND StockQty >= @Qty;", conn, tx))
                    {
                        cmdStock.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);

                        int affected = cmdStock.ExecuteNonQuery();
                        if (affected == 0)
                            throw new InvalidOperationException($"Insufficient stock for '{item.ProductName}'. Transaction rolled back.");
                    }

                    using (var cmdItem = new SqlCommand(@"
                        INSERT INTO dbo.SaleItems (SaleId, ProductId, Quantity, UnitPrice)
                        VALUES (@SaleId, @ProductId, @Quantity, @UnitPrice);", conn, tx))
                    {
                        cmdItem.Parameters.AddWithValue("@SaleId", newSaleId);
                        cmdItem.Parameters.AddWithValue("@ProductId", item.ProductId);
                        cmdItem.Parameters.AddWithValue("@Quantity", item.Quantity);
                        cmdItem.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                        cmdItem.ExecuteNonQuery();
                    }
                }

                tx.Commit();

                string receiptText = BuildReceiptText(newSaleId, customerName, subtotal, discount, totalAmount, amountPaid, changeAmount, paymentMethod);

                _cart.Clear();
                _txtDiscount.Text = "0.00";
                _txtAmountPaid.Text = "0.00";
                RefreshCartGrid();
                LoadProducts();

                ShowReceiptDialog(newSaleId, receiptText);
            }
            catch (Exception ex)
            {
                try { tx.Rollback(); } catch { }
                MessageBox.Show("Sale failed and was rolled back:\n\n" + ex.Message,
                    "Transaction Rolled Back", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildReceiptText(int saleId, string customerName, decimal subtotal, decimal discount,
            decimal total, decimal paid, decimal change, string paymentMethod)
        {
            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("           YKURAT MOTOR SHOP            ");
            sb.AppendLine("        Parts & Motorcycle POS          ");
            sb.AppendLine("========================================");
            sb.AppendLine($"Receipt # : SALE-{saleId:D5}");
            sb.AppendLine($"Date      : {DateTime.Now:yyyy-MM-dd hh:mm tt}");
            sb.AppendLine($"Cashier   : {Session.FullName ?? "Staff"}");
            sb.AppendLine($"Customer  : {customerName}");
            sb.AppendLine("----------------------------------------");
            sb.AppendLine($"{"ITEM",-22} {"QTY",3} {"TOTAL",12}");
            sb.AppendLine("----------------------------------------");

            foreach (var item in _cart)
            {
                string shortName = item.ProductName.Length > 22
                    ? item.ProductName[..19] + "..."
                    : item.ProductName;
                sb.AppendLine($"{shortName,-22} {item.Quantity,3} {item.LineTotal,12:N2}");
            }

            sb.AppendLine("----------------------------------------");
            sb.AppendLine($"{"Subtotal:",-26} {subtotal,12:N2}");
            sb.AppendLine($"{"Discount:",-26} {discount,12:N2}");
            sb.AppendLine($"{"TOTAL DUE:",-26} {total,12:N2}");
            sb.AppendLine($"{"Payment (" + paymentMethod + "):",-26} {paid,12:N2}");
            sb.AppendLine($"{"Change:",-26} {change,12:N2}");
            sb.AppendLine("========================================");
            sb.AppendLine("   Thank you for riding with Ykurat!    ");
            sb.AppendLine("========================================");
            return sb.ToString();
        }

        private void ShowReceiptDialog(int saleId, string receiptText)
        {
            using var dlg = new Form
            {
                Text = $"Receipt #SALE-{saleId:D5}",
                Size = new Size(430, 540),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = _bgPanel
            };

            var txtReceipt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.None,
                Text = receiptText
            };

            var pnlBtns = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = _bgPanel };
            var btnPrint = CreateButton("Print Receipt", _crimson, Color.White);
            btnPrint.Size = new Size(135, 36);
            btnPrint.Location = new Point(115, 10);
            btnPrint.Click += (_, _) =>
            {
                using var doc = new PrintDocument();
                doc.PrintPage += (_, e) =>
                {
                    e.Graphics?.DrawString(receiptText, new Font("Consolas", 10), Brushes.Black, 20, 20);
                };
                using var preview = new PrintPreviewDialog { Document = doc, Width = 600, Height = 700 };
                preview.ShowDialog(dlg);
            };

            var btnClose = CreateButton("Done", Color.FromArgb(44, 36, 40), Color.White);
            btnClose.Size = new Size(100, 36);
            btnClose.Location = new Point(260, 10);
            btnClose.Click += (_, _) => dlg.Close();

            pnlBtns.Controls.AddRange(new Control[] { btnPrint, btnClose });
            dlg.Controls.Add(txtReceipt);
            dlg.Controls.Add(pnlBtns);
            dlg.ShowDialog(this);
        }
    }
}