using System;
using System.Windows.Forms;

namespace YkuratMotorShop
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Stop early with a clear message if the database is unreachable.
            if (!DbHelper.CanConnect(out string? error))
            {
                MessageBox.Show("Cannot connect to the database:\n\n" + error,
                    "YkuratMotorShop", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return; // closed or cancelled
            }

            Application.Run(new MainForm());
        }
    }
}