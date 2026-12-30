using Microsoft.Win32;

namespace UndimOLED;

/// <summary>The Start with Windows tick: the Run key of the current user. No admin rights needed.</summary>
internal static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "UndimOLED";

    /// <summary>True when the Run value names this exe, so the tick shows.</summary>
    public static bool IsOn()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKey);
        return key?.GetValue(ValueName) is string data && NamesThisExe(data, ExePath);
    }

    public static void Set(bool on)
    {
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey, writable: true);
        if (on)
            key.SetValue(ValueName, $"\"{ExePath}\"");
        else
            key.DeleteValue(ValueName, throwOnMissingValue: false);
    }

    private static string ExePath => Environment.ProcessPath ?? throw new InvalidOperationException("Windows did not say where the exe is.");

    /// <summary>True when the stored value, quoted or not, names this exe.</summary>
    internal static bool NamesThisExe(string data, string exePath) =>
        string.Equals(data.Trim('"'), exePath, StringComparison.OrdinalIgnoreCase);
}
