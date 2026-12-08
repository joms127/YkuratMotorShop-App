using System;
using System.Windows.Forms;

namespace YkuratMotorShop
{
    internal static class Program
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

            while (true)
            {
                // 1. Show Landing Page
                using var landing = new LandingForm();
                if (landing.ShowDialog() != DialogResult.OK)
                    return; // User closed the app

                // 2. Show Login Page
                using var login = new LoginForm();
                DialogResult loginResult = login.ShowDialog();

                if (loginResult == DialogResult.Retry)
                    continue; // User clicked "← Back to Landing Page"

                if (loginResult != DialogResult.OK)
                    return; // User closed Login

                // 3. Login succeeded -> Launch MainForm
                Application.Run(new MainForm());
                return;
            }
        }
    }
}