using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace YkuratMotorShop
{
    /// <summary>
    /// Customers CRUD (same pattern as ProductsForm).
    /// Delete is a real delete. If the customer already has sales,
    /// SQL Server blocks it (foreign key) and we show a friendly message.
    /// </summary>
    public class CustomersForm : Form
    {
        private readonly DataGridView dgv = new DataGridView();
        private readonly TextBox txtSearch = new TextBox();

        private readonly TextBox txtName = new TextBox();
        private readonly TextBox txtContact = new TextBox();
        private readonly TextBox txtAddress = new TextBox();
        private readonly TextBox txtModel = new TextBox();
        private readonly TextBox txtPlate = new TextBox();

        private readonly Button btnAdd = new Button { Text = "Add" };
        private readonly Button btnUpdate = new Button { Text = "Update" };
        private readonly Button btnDelete = new Button { Text = "Delete" };
        private readonly Button btnClear = new Button { Text = "Clear" };

        private int selectedId = 0; // 0 = nothing selected

        public CustomersForm()
        {
            Text = "Customers";
            Size = new Size(1000, 560);
            StartPosition = FormStartPosition.CenterParent;

            BuildLayout();
            LoadCustomers();
        }

        // ---------- UI ----------
        private void BuildLayout()
        {
            var left = new Panel { Dock = DockStyle.Left, Width = 300, Padding = new Padding(10) };
            int y = 10;
            AddRow(left, "Full name", txtName, ref y);
            AddRow(left, "Contact no.", txtContact, ref y);
            AddRow(left, "Address", txtAddress, ref y);
            AddRow(left, "Motorcycle model", txtModel, ref y);
            AddRow(left, "Plate no.", txtPlate, ref y);

            btnAdd.SetBounds(10, y + 10, 130, 32);
            btnUpdate.SetBounds(150, y + 10, 130, 32);
            btnDelete.SetBounds(10, y + 50, 130, 32);
            btnClear.SetBounds(150, y + 50, 130, 32);
            left.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            var top = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10, 8, 10, 0) };
            var lblSearch = new Label { Text = "Search:", AutoSize = true, Location = new Point(10, 12) };
            txtSearch.Location = new Point(70, 8);
            txtSearch.Width = 300;
            txtSearch.TextChanged += (s, e) => LoadCustomers();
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
        private void LoadCustomers()
        {
            try
            {
                var dt = DbHelper.GetTable(
                    "SELECT CustomerId, FullName, ContactNo, Address, MotorcycleModel, PlateNo " +
                    "FROM Customers " +
                    "WHERE FullName LIKE @s OR ContactNo LIKE @s OR PlateNo LIKE @s " +
                    "ORDER BY FullName",
                    new SqliteParameter("@s", "%" + txtSearch.Text.Trim() + "%"));

                dgv.DataSource = dt;
                dgv.Columns["CustomerId"]!.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load customers:\n" + ex.Message);
            }
        }

        // ---------- EVENTS ----------
        private void dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["CustomerId"].Value);
            txtName.Text = row.Cells["FullName"].Value?.ToString();
            txtContact.Text = row.Cells["ContactNo"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
            txtModel.Text = row.Cells["MotorcycleModel"].Value?.ToString();
            txtPlate.Text = row.Cells["PlateNo"].Value?.ToString();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            try
            {
                DbHelper.Execute(
                    "INSERT INTO Customers (FullName, ContactNo, Address, MotorcycleModel, PlateNo) " +
                    "VALUES (@name, @contact, @address, @model, @plate)",
                    Params());
                MessageBox.Show("Customer added.");
                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add customer:\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Select a customer from the list first."); return; }
            if (!ValidateInputs()) return;
            try
            {
                var ps = Params();
                Array.Resize(ref ps, ps.Length + 1);
                ps[ps.Length - 1] = new SqliteParameter("@id", selectedId);

                DbHelper.Execute(
                    "UPDATE Customers SET FullName=@name, ContactNo=@contact, Address=@address, " +
                    "MotorcycleModel=@model, PlateNo=@plate WHERE CustomerId=@id", ps);
                MessageBox.Show("Customer updated.");
                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update customer:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Select a customer from the list first."); return; }
            if (MessageBox.Show("Delete this customer?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.Execute("DELETE FROM Customers WHERE CustomerId=@id",
                    new SqliteParameter("@id", selectedId));
                ClearFields();
                LoadCustomers();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // foreign key violation
            {
                MessageBox.Show("This customer has sales records, so they can't be deleted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete customer:\n" + ex.Message);
            }
        }

        // ---------- HELPERS ----------
        private SqliteParameter[] Params()
        {
            return new[]
            {
                new SqliteParameter("@name", txtName.Text.Trim()),
                new SqliteParameter("@contact", OrNull(txtContact.Text)),
                new SqliteParameter("@address", OrNull(txtAddress.Text)),
                new SqliteParameter("@model", OrNull(txtModel.Text)),
                new SqliteParameter("@plate", OrNull(txtPlate.Text))
            };
        }

        private static object OrNull(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? DBNull.Value : text.Trim();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Full name is required.");
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            selectedId = 0;
            txtName.Clear(); txtContact.Clear(); txtAddress.Clear();
            txtModel.Clear(); txtPlate.Clear();
            txtName.Focus();
        }
    }
}
