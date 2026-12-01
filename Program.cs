using AppNetworkToggle;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var instance = new Mutex(true, @"Local\AppNetworkToggle", out bool firstInstance);
        if (!firstInstance)
        {
            MessageBox.Show("App Network Toggle is already open.", "App Network Toggle");
            return;
        }

        try
        {
            Application.Run(new MainWindow());
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "App Network Toggle",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
