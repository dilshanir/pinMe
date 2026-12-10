namespace PinMe;

static class Program
{
    [STAThread]
    static void Main()
    {
        // One instance only, otherwise the second one fights for the hotkey.
        using var mutex = new Mutex(true, "PinMe.SingleInstance", out bool first);
        if (!first) return;
        ApplicationConfiguration.Initialize();
        Application.Run(new TrayApp());
    }
}
