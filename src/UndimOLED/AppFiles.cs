using System.Globalization;

namespace UndimOLED;

/// <summary>The settings and the log, in %LOCALAPPDATA%\UndimOLED.</summary>
internal sealed class AppFiles
{
    private readonly string _settingsFile;
    private readonly string _logFile;

    public AppFiles(string folder)
    {
        Directory.CreateDirectory(folder);
        _settingsFile = Path.Combine(folder, "settings.txt");
        _logFile = Path.Combine(folder, "log.txt");
    }

    /// <summary>Returns the saved settings, or the defaults when there is no file yet.</summary>
    public Settings ReadSettings()
    {
        if (!File.Exists(_settingsFile))
            return Settings.Default;

        string[] lines = File.ReadAllLines(_settingsFile);
        if (lines.Length == 2
            && int.TryParse(lines[0], CultureInfo.InvariantCulture, out int brightness)
            && int.TryParse(lines[1], CultureInfo.InvariantCulture, out int minutes)
            && Settings.BrightnessChoices.Contains(brightness)
            && Settings.MinuteChoices.Contains(minutes))
        {
            return new Settings(brightness, minutes);
        }

        throw new InvalidDataException($"{_settingsFile} must hold a brightness from 3 to 10 and minutes from 1 to 5. Delete the file and start UndimOLED again.");
    }

    public void SaveSettings(Settings settings) =>
        File.WriteAllText(_settingsFile, string.Create(CultureInfo.InvariantCulture, $"{settings.Brightness}\n{settings.Minutes}\n"));

    public void Log(string text) =>
        File.AppendAllText(_logFile, string.Create(CultureInfo.InvariantCulture, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {text}{Environment.NewLine}"));
}
