namespace UndimOLED;

internal static class MessageLoop
{
    /// <summary>Handles messages until the program ends.</summary>
    public static void Run()
    {
        while (NativeMethods.GetMessage(out var message, 0, 0, 0) > 0)
        {
            NativeMethods.DispatchMessage(message);
        }
    }

    /// <summary>Handles the messages that wait now. Returns false when the program must end.</summary>
    public static bool HandleWaiting()
    {
        while (NativeMethods.PeekMessage(out var message, 0, 0, 0, NativeMethods.PmRemove))
        {
            if (message.Id == NativeMethods.WmQuit)
            {
                // Put it back for Run
                NativeMethods.PostQuitMessage(0);
                return false;
            }

            NativeMethods.DispatchMessage(message);
        }

        return true;
    }
}
