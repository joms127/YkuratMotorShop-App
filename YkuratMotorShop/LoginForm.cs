using System;
<<<<<<< HEAD
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
=======
using System.Drawing;
>>>>>>> 7f7f7a052315859f3b95432733e128ad3ccc0346
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace YkuratMotorShop
{
    public class LoginForm : Form
    {
<<<<<<< HEAD
        private Point? _dragStart;
        private TextBox _txtUsername = null!;
        private TextBox _txtPassword = null!;
        private Label _lblError = null!;
        private bool _showPassword = false;

        private readonly Color _bgDark = Color.FromArgb(18, 11, 12);
        private readonly Color _crimsonBright = Color.FromArgb(224, 34, 42);
        private readonly Color _crimsonDeep = Color.FromArgb(108, 12, 18);
=======
        private readonly TextBox txtUsername = new TextBox();
        private readonly TextBox txtPassword = new TextBox();
        private readonly Button btnLogin = new Button();
>>>>>>> 7f7f7a052315859f3b95432733e128ad3ccc0346

        public LoginForm()
        {
            Text = "YkuratMotorShop - Login";
<<<<<<< HEAD
            AutoScaleMode = AutoScaleMode.None;
            Size = new Size(820, 480);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            BackColor = _bgDark;

            BuildUI();

            MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) _dragStart = e.Location; };
            MouseMove += (_, e) =>
            {
                if (_dragStart.HasValue)
                    Location = new Point(Left + e.X - _dragStart.Value.X, Top + e.Y - _dragStart.Value.Y);
            };
            MouseUp += (_, _) => _dragStart = null;
        }

        private void BuildUI()
        {
            // Close button (top-right)
            var btnClose = new Button
            {
                Text = "✕",
                Size = new Size(34, 34),
                Location = new Point(Width - 46, 14),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 0, 0, 0);
            btnClose.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnClose);

            // Left Side: "Login" Header
            Controls.Add(new Label
            {
                Text = "Login",
                Location = new Point(55, 58),
                Size = new Size(270, 44),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 22, FontStyle.Bold)
            });

            // Username Field
            Controls.Add(new Label
            {
                Text = "Username",
                Location = new Point(55, 126),
                AutoSize = true,
                ForeColor = Color.FromArgb(190, 190, 195),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f)
            });

            _txtUsername = new TextBox
            {
                Location = new Point(58, 152),
                Width = 264,
                BorderStyle = BorderStyle.None,
                BackColor = _bgDark,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11.5f)
            };
            _txtUsername.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _txtPassword.Focus();
                }
            };
            Controls.Add(_txtUsername);

            // Password Field
            Controls.Add(new Label
            {
                Text = "Password",
                Location = new Point(55, 208),
                AutoSize = true,
                ForeColor = Color.FromArgb(190, 190, 195),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f)
            });

            _txtPassword = new TextBox
            {
                Location = new Point(58, 234),
                Width = 220,
                BorderStyle = BorderStyle.None,
                BackColor = _bgDark,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11.5f),
                UseSystemPasswordChar = true
            };
            _txtPassword.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    HandleLogin();
                }
            };
            Controls.Add(_txtPassword);

            // Show / Hide password toggle
            var lblToggle = new Label
            {
                Text = "Show",
                Location = new Point(284, 236),
                AutoSize = true,
                ForeColor = Color.FromArgb(180, 180, 185),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            lblToggle.Click += (_, _) =>
            {
                _showPassword = !_showPassword;
                _txtPassword.UseSystemPasswordChar = !_showPassword;
                lblToggle.Text = _showPassword ? "Hide" : "Show";
            };
            Controls.Add(lblToggle);

            // Error label
            _lblError = new Label
            {
                Text = "",
                Location = new Point(55, 274),
                Size = new Size(270, 34),
                ForeColor = Color.FromArgb(255, 110, 110),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.5f),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(_lblError);

            // Pill-shaped Gradient Login Button
            var btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(55, 316),
                Size = new Size(270, 44),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = _crimsonBright,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0, 0, btnLogin.Width - 1, btnLogin.Height - 1);
                using var path = CreateRoundedPath(r, 21);
                btnLogin.Region = new Region(path);
                using var grad = new LinearGradientBrush(r, _crimsonBright, _crimsonDeep, 90f);
                e.Graphics.FillPath(grad, path);
                using var border = new Pen(Color.FromArgb(255, 95, 95), 1.2f);
                e.Graphics.DrawPath(border, path);
                TextRenderer.DrawText(e.Graphics, btnLogin.Text, btnLogin.Font, r, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnLogin.Click += (_, _) => HandleLogin();
            Controls.Add(btnLogin);

            // Back to Landing Link
            var lblBack = new Label
            {
                Text = "← Back to Landing Page",
                Location = new Point(55, 380),
                Size = new Size(270, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(230, 80, 85),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            lblBack.Click += (_, _) => { DialogResult = DialogResult.Retry; Close(); };
            Controls.Add(lblBack);

            // Right Side: WELCOME BACK! (fits cleanly on 1 line)
            Controls.Add(new Label
            {
                Text = "WELCOME BACK!",
                Location = new Point(430, 174),
                Size = new Size(350, 44),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            });

            Controls.Add(new Label
            {
                Text = "YkuratMotorShop Staff Portal.\nPlease login to continue.",
                Location = new Point(470, 224),
                Size = new Size(310, 48),
                TextAlign = ContentAlignment.TopRight,
                ForeColor = Color.FromArgb(245, 225, 225),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10.5f)
            });
        }

        private void HandleLogin()
        {
            string username = _txtUsername.Text.Trim();
            string password = _txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                _lblError.Text = "Please enter both username and password.";
=======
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
>>>>>>> 7f7f7a052315859f3b95432733e128ad3ccc0346
                return;
            }

            try
            {
<<<<<<< HEAD
                DataTable dt = DbHelper.GetTable(
                    "SELECT TOP 1 * FROM Users WHERE Username = @u",
                    new SqlParameter("@u", username));

                if (dt.Rows.Count == 0)
                {
                    _lblError.Text = "Username not found.";
                    return;
                }

                DataRow row = dt.Rows[0];

                // Supports either PasswordHash or Password column name
                string colName = dt.Columns.Contains("PasswordHash") ? "PasswordHash" : "Password";
                string stored = (row[colName]?.ToString() ?? "").Trim();
                string hashedInput = PasswordHelper.Hash(password);

                bool passwordMatches =
                    string.Equals(stored, hashedInput, StringComparison.OrdinalIgnoreCase) ||
                    stored == password;

                if (!passwordMatches)
                {
                    _lblError.Text = "Incorrect password. Try your seeded password.";
                    return;
                }

                if (dt.Columns.Contains("IsActive") && !Convert.ToBoolean(row["IsActive"]))
                {
                    _lblError.Text = "This account is deactivated.";
                    return;
                }

                Session.UserId = Convert.ToInt32(row["UserId"]);
                Session.FullName = row["FullName"]?.ToString() ?? username;
                Session.Role = row["Role"]?.ToString() ?? "Cashier";

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _lblError.Text = "DB Error: " + ex.Message;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Diagonal Crimson Gradient on the Right Half
            Point[] diagonalPoly =
            {
                new Point(340, 0),
                new Point(Width, 0),
                new Point(Width, Height),
                new Point(580, Height)
            };
            using (var redGrad = new LinearGradientBrush(
                new Point(340, Height), new Point(Width, 0), _crimsonDeep, _crimsonBright))
            {
                g.FillPolygon(redGrad, diagonalPoly);
            }

            using (var divPen = new Pen(Color.FromArgb(255, 80, 80), 1.5f))
                g.DrawLine(divPen, 340, 0, 580, Height);

            // 2. White Underlines under Username & Password TextBoxes
            using (var linePen = new Pen(Color.FromArgb(180, 255, 255, 255), 1.3f))
            {
                g.DrawLine(linePen, 55, 180, 325, 180);
                g.DrawLine(linePen, 55, 262, 325, 262);
            }

            // 3. Glowing Crimson Outer Rounded Border
            using var outerPath = CreateRoundedPath(new Rectangle(1, 1, Width - 3, Height - 3), 18);
            using var glowPen = new Pen(Color.FromArgb(90, 255, 50, 50), 6f);
            using var crispPen = new Pen(Color.FromArgb(255, 70, 70), 2f);
            g.DrawPath(glowPen, outerPath);
            g.DrawPath(crispPen, outerPath);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            using var path = CreateRoundedPath(ClientRectangle, 18);
            Region = new Region(path);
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
    }
}
=======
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
>>>>>>> 7f7f7a052315859f3b95432733e128ad3ccc0346
