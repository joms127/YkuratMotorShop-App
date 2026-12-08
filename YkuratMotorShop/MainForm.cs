using System;
using System.Windows.Forms;

namespace YkuratMotorShop
{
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
