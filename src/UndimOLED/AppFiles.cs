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
        if (lines.Length is not (2 or 3))
            throw SettingsError();

        if (!int.TryParse(lines[0], CultureInfo.InvariantCulture, out int brightness)
            || !Settings.BrightnessChoices.Contains(brightness)
            || !int.TryParse(lines[1], CultureInfo.InvariantCulture, out int minutes)
            || !Settings.MinuteChoices.Contains(minutes))
        {
            throw SettingsError();
        }

        FlashLength flash = FlashLength.Normal;
        if (lines.Length == 3 && !TryParseFlash(lines[2], out flash))
            throw SettingsError();

        return new Settings(brightness, minutes, flash);
    }

    public void SaveSettings(Settings settings) =>
        File.WriteAllText(_settingsFile, string.Create(CultureInfo.InvariantCulture, $"{settings.Brightness}\n{settings.Minutes}\n{settings.Flash}\n"));

    public void Log(string text) =>
        File.AppendAllText(_logFile, string.Create(CultureInfo.InvariantCulture, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {text}{Environment.NewLine}"));

    // Enum.TryParse also reads a number such as "0", so compare the word with the names first
    private static bool TryParseFlash(string word, out FlashLength flash)
    {
        if (Enum.GetNames<FlashLength>().Contains(word))
        {
            flash = Enum.Parse<FlashLength>(word);
            return true;
        }

        flash = default;
        return false;
    }

    private InvalidDataException SettingsError() =>
        new($"{_settingsFile} must hold two or three lines: a brightness from 3 to 10, minutes from 1 to 5, and optionally a flash length (Shortest, Short, Normal, Long or Longest). Delete the file and start UndimOLED again.");
}
