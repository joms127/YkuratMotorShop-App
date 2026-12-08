namespace YkuratMotorShop;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        if (DbHelper.CanConnect(out string error))
            MessageBox.Show("Connected to YkuratMotorShopDB!");
        else
            MessageBox.Show("Connection failed:\n" + error);
        Application.Run(new Form1());
    }
}