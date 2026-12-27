using System.Globalization;

namespace UndimOLED;

/// <summary>The saved step and the log, in %LOCALAPPDATA%\UndimOLED.</summary>
internal sealed class AppFiles
{
    private readonly string _stepFile;
    private readonly string _logFile;

    public AppFiles(string folder)
    {
        Directory.CreateDirectory(folder);
        _stepFile = Path.Combine(folder, "step.txt");
        _logFile = Path.Combine(folder, "log.txt");
    }

    /// <summary>Returns the index of the saved step, or null when there is none.</summary>
    public int? ReadStep()
    {
        if (!File.Exists(_stepFile))
            return null;

        if (!int.TryParse(File.ReadAllText(_stepFile), CultureInfo.InvariantCulture, out int number) || number < 1 || number > Step.All.Count)
            throw new InvalidDataException($"{_stepFile} must hold a number from 1 to {Step.All.Count}. Delete the file and start UndimOLED again.");

        return number - 1;
    }

    public void SaveStep(int index) => File.WriteAllText(_stepFile, (index + 1).ToString(CultureInfo.InvariantCulture));

    public void Log(string text) =>
        File.AppendAllText(_logFile, string.Create(CultureInfo.InvariantCulture, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {text}{Environment.NewLine}"));
}
