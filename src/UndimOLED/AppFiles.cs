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

    /// <summary>Returns the saved settings, or the defaults when there is no file yet.
    /// A file of two lines, from before the flash length existed, reads as Normal.</summary>
    public Settings ReadSettings()
    {
        if (!File.Exists(_settingsFile))
            return Settings.Default;

        string[] lines = File.ReadAllLines(_settingsFile);
        // A file of two lines has no flash length
        string word = lines.Length == 3 ? lines[2] : nameof(FlashLength.Normal);
        if (lines.Length is 2 or 3
            && int.TryParse(lines[0], CultureInfo.InvariantCulture, out int brightness)
            && int.TryParse(lines[1], CultureInfo.InvariantCulture, out int minutes)
            && Settings.BrightnessChoices.Contains(brightness)
            && Settings.MinuteChoices.Contains(minutes)
            // Enum.Parse also reads a number, so compare with the names first
            && Enum.GetNames<FlashLength>().Contains(word))
        {
            return new Settings(brightness, minutes, Enum.Parse<FlashLength>(word));
        }

        throw new InvalidDataException($"{_settingsFile} must hold two or three lines: a brightness from 3 to 10, minutes from 1 to 5, and optionally a flash length (Shortest, Short, Normal, Long or Longest). Delete the file and start UndimOLED again.");
    }

    public void SaveSettings(Settings settings) =>
        File.WriteAllText(_settingsFile, string.Create(CultureInfo.InvariantCulture, $"{settings.Brightness}\n{settings.Minutes}\n{settings.Flash}\n"));

    public void Log(string text) =>
        File.AppendAllText(_logFile, string.Create(CultureInfo.InvariantCulture, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {text}{Environment.NewLine}"));
}
