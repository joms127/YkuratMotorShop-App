using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace YkuratMotorShop
{
    /// <summary>
    /// Products CRUD. Copy this pattern for Customers / Suppliers:
    /// same layout, different table, different fields.
    /// "Delete" is a soft delete (IsActive = 0) so old sales keep working.
    /// </summary>
    public class ProductsForm : Form
    {
        private readonly DataGridView dgv = new DataGridView();
        private readonly TextBox txtSearch = new TextBox();

        private readonly TextBox txtSku = new TextBox();
        private readonly TextBox txtName = new TextBox();
        private readonly ComboBox cboCategory = new ComboBox();
        private readonly TextBox txtBrand = new TextBox();
        private readonly TextBox txtCost = new TextBox();
        private readonly TextBox txtPrice = new TextBox();
        private readonly TextBox txtStock = new TextBox();
        private readonly TextBox txtReorder = new TextBox();

        private readonly Button btnAdd = new Button { Text = "Add" };
        private readonly Button btnUpdate = new Button { Text = "Update" };
        private readonly Button btnDelete = new Button { Text = "Delete" };
        private readonly Button btnClear = new Button { Text = "Clear" };

        private int selectedId = 0; // 0 = nothing selected

        public ProductsForm()
        {
            Text = "Products";
            Size = new Size(1100, 620);
            StartPosition = FormStartPosition.CenterParent;

            BuildLayout();
            LoadCategories();
            LoadProducts();
        }

        // ---------- UI ----------
        private void BuildLayout()
        {
            var left = new Panel { Dock = DockStyle.Left, Width = 300, Padding = new Padding(10) };
            int y = 10;
            AddRow(left, "SKU", txtSku, ref y);
            AddRow(left, "Product name", txtName, ref y);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            AddRow(left, "Category", cboCategory, ref y);
            AddRow(left, "Brand", txtBrand, ref y);
            AddRow(left, "Cost price", txtCost, ref y);
            AddRow(left, "Selling price", txtPrice, ref y);
            AddRow(left, "Stock quantity", txtStock, ref y);
            AddRow(left, "Reorder level", txtReorder, ref y);

            btnAdd.SetBounds(10, y + 10, 130, 32);
            btnUpdate.SetBounds(150, y + 10, 130, 32);
            btnDelete.SetBounds(10, y + 50, 130, 32);
            btnClear.SetBounds(150, y + 50, 130, 32);
            left.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            var top = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10, 8, 10, 0) };
            var lblSearch = new Label { Text = "Search:", AutoSize = true, Location = new Point(10, 12) };
            txtSearch.Location = new Point(70, 8);
            txtSearch.Width = 300;
            txtSearch.TextChanged += (s, e) => LoadProducts();
            top.Controls.AddRange(new Control[] { lblSearch, txtSearch });

            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.CellClick += dgv_CellClick;

            Controls.Add(dgv);   // Fill goes first
            Controls.Add(top);
            Controls.Add(left);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (s, e) => ClearFields();
        }

        private static void AddRow(Panel p, string label, Control c, ref int y)
        {
            p.Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(10, y) });
            c.Location = new Point(10, y + 18);
            c.Width = 270;
            p.Controls.Add(c);
            y += 50;
        }

        // ---------- DATA ----------
        private void LoadCategories()
        {
            var dt = DbHelper.GetTable("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName");
            cboCategory.DataSource = dt;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
        }

        private void LoadProducts()
        {
            try
            {
                var dt = DbHelper.GetTable(
                    "SELECT p.ProductId, p.SKU, p.ProductName, c.CategoryName, p.Brand, " +
                    "       p.CostPrice, p.UnitPrice, p.StockQty, p.ReorderLevel, p.CategoryId " +
                    "FROM Products p JOIN Categories c ON c.CategoryId = p.CategoryId " +
                    "WHERE p.IsActive = 1 AND (p.ProductName LIKE @s OR p.SKU LIKE @s) " +
                    "ORDER BY p.ProductName",
                    new SqlParameter("@s", "%" + txtSearch.Text.Trim() + "%"));

                dgv.DataSource = dt;
                dgv.Columns["ProductId"]!.Visible = false;
                dgv.Columns["CategoryId"]!.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products:\n" + ex.Message);
            }
        }

        // ---------- EVENTS ----------
        private void dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["ProductId"].Value);
            txtSku.Text = row.Cells["SKU"].Value?.ToString();
            txtName.Text = row.Cells["ProductName"].Value?.ToString();
            cboCategory.SelectedValue = row.Cells["CategoryId"].Value;
            txtBrand.Text = row.Cells["Brand"].Value?.ToString();
            txtCost.Text = row.Cells["CostPrice"].Value?.ToString();
            txtPrice.Text = row.Cells["UnitPrice"].Value?.ToString();
            txtStock.Text = row.Cells["StockQty"].Value?.ToString();
            txtReorder.Text = row.Cells["ReorderLevel"].Value?.ToString();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ReadInputs(out decimal cost, out decimal price, out int stock, out int reorder)) return;
            try
            {
                DbHelper.Execute(
                    "INSERT INTO Products (SKU, ProductName, CategoryId, Brand, CostPrice, UnitPrice, StockQty, ReorderLevel) " +
                    "VALUES (@sku, @name, @cat, @brand, @cost, @price, @stock, @reorder)",
                    Params(cost, price, stock, reorder));
                MessageBox.Show("Product added.");
                ClearFields();
                LoadProducts();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("That SKU already exists. Use a different SKU.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add product:\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Select a product from the list first."); return; }
            if (!ReadInputs(out decimal cost, out decimal price, out int stock, out int reorder)) return;
            try
            {
                var ps = Params(cost, price, stock, reorder);
                Array.Resize(ref ps, ps.Length + 1);
                ps[ps.Length - 1] = new SqlParameter("@id", selectedId);

                DbHelper.Execute(
                    "UPDATE Products SET SKU=@sku, ProductName=@name, CategoryId=@cat, Brand=@brand, " +
                    "CostPrice=@cost, UnitPrice=@price, StockQty=@stock, ReorderLevel=@reorder " +
                    "WHERE ProductId=@id", ps);
                MessageBox.Show("Product updated.");
                ClearFields();
                LoadProducts();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("That SKU already exists. Use a different SKU.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update product:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Select a product from the list first."); return; }
            if (MessageBox.Show("Remove this product from the list?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.Execute("UPDATE Products SET IsActive = 0 WHERE ProductId=@id",
                    new SqlParameter("@id", selectedId));
                ClearFields();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete product:\n" + ex.Message);
            }
        }

        // ---------- HELPERS ----------
        private SqlParameter[] Params(decimal cost, decimal price, int stock, int reorder)
        {
            return new[]
            {
                new SqlParameter("@sku", txtSku.Text.Trim()),
                new SqlParameter("@name", txtName.Text.Trim()),
                new SqlParameter("@cat", cboCategory.SelectedValue),
                new SqlParameter("@brand", string.IsNullOrWhiteSpace(txtBrand.Text) ? DBNull.Value : txtBrand.Text.Trim()),
                new SqlParameter("@cost", cost),
                new SqlParameter("@price", price),
                new SqlParameter("@stock", stock),
                new SqlParameter("@reorder", reorder)
            };
        }

        private bool ReadInputs(out decimal cost, out decimal price, out int stock, out int reorder)
        {
            cost = 0; price = 0; stock = 0; reorder = 0;

            if (string.IsNullOrWhiteSpace(txtSku.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("SKU and product name are required."); return false; }

            if (cboCategory.SelectedValue == null)
            { MessageBox.Show("Please choose a category."); return false; }

            if (!decimal.TryParse(txtCost.Text, out cost) || cost < 0)
            { MessageBox.Show("Cost price must be a number (0 or more)."); return false; }

            if (!decimal.TryParse(txtPrice.Text, out price) || price < 0)
            { MessageBox.Show("Selling price must be a number (0 or more)."); return false; }

            if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
            { MessageBox.Show("Stock must be a whole number (0 or more)."); return false; }

            if (!int.TryParse(txtReorder.Text, out reorder) || reorder < 0)
            { MessageBox.Show("Reorder level must be a whole number (0 or more)."); return false; }

            return true;
        }

        private void ClearFields()
        {
            selectedId = 0;
            txtSku.Clear(); txtName.Clear(); txtBrand.Clear();
            txtCost.Clear(); txtPrice.Clear(); txtStock.Clear(); txtReorder.Clear();
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            txtSku.Focus();
        }
    }
}
