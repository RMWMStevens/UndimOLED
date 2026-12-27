namespace UndimOLED;

internal static class Program
{
    private static int Main()
    {
        using var single = new Mutex(true, "UndimOLED", out bool isFirst);
        if (!isFirst)
            return ShowError("UndimOLED already runs: look for its icon next to the clock.");

        try
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            using var app = new TrayApp(new AppFiles(Path.Combine(localAppData, "UndimOLED")));
            MessageLoop.Run();
            return app.Failure is null ? 0 : ShowError(app.Failure.Message);
        }
        catch (Exception exception)
        {
            return ShowError(exception.Message);
        }
    }

    private static int ShowError(string text)
    {
        NativeMethods.MessageBox(0, text, "UndimOLED", NativeMethods.MbIconError);
        return 1;
    }
}
