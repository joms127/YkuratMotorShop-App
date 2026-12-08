using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace YkuratMotorShop
{
    public class LoginForm : Form
    {
        private readonly TextBox txtUsername = new TextBox();
        private readonly TextBox txtPassword = new TextBox();
        private readonly Button btnLogin = new Button();

        public LoginForm()
        {
            Text = "YkuratMotorShop - Login";
            ClientSize = new Size(340, 230);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var title = new Label
            {
                Text = "YkuratMotorShop",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            var lblUser = new Label { Text = "Username", AutoSize = true, Location = new Point(20, 65) };
            txtUsername.Location = new Point(20, 85);
            txtUsername.Width = 300;

            var lblPass = new Label { Text = "Password", AutoSize = true, Location = new Point(20, 120) };
            txtPassword.Location = new Point(20, 140);
            txtPassword.Width = 300;
            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Text = "Login";
            btnLogin.Location = new Point(20, 180);
            btnLogin.Size = new Size(300, 32);
            btnLogin.Click += btnLogin_Click;

            Controls.AddRange(new Control[] { title, lblUser, txtUsername, lblPass, txtPassword, btnLogin });
            AcceptButton = btnLogin; // Enter key = Login
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            try
            {
                string hash = PasswordHelper.Hash(txtPassword.Text);
                var dt = DbHelper.GetTable(
                    "SELECT UserId, FullName, Role FROM Users " +
                    "WHERE Username=@u AND PasswordHash=@p AND IsActive=1",
                    new SqlParameter("@u", txtUsername.Text.Trim()),
                    new SqlParameter("@p", hash));

                if (dt.Rows.Count == 1)
                {
                    Session.UserId = Convert.ToInt32(dt.Rows[0]["UserId"]);
                    Session.FullName = dt.Rows[0]["FullName"].ToString() ?? "";
                    Session.Role = dt.Rows[0]["Role"].ToString() ?? "";
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Wrong username or password.", "Login failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message);
            }
        }
    }
}
