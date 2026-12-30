using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UndimOLED;

/// <summary>The tray icon, its menu and the automatic repeat.</summary>
internal sealed unsafe class TrayApp : IDisposable
{
    private const string ClassName = "UndimOLED.Tray";
    private const uint TrayMessage = NativeMethods.WmApp + 1;
    private const int ExitCommand = 1, AutostartCommand = 2, BrightnessBase = 100, FrequencyBase = 200, FlashBase = 300;
    private const uint CheckEveryMs = 5000;

    // The command ids of the flash list, so CheckRadio can mark the picked one
    private static readonly int[] FlashCommands = [.. Enum.GetValues<FlashLength>().Select(flash => (int)flash)];

    // Windows calls a static method, so it needs a way back to this object
    private static TrayApp? _current;

    private readonly AppFiles _files;
    private readonly FlashTimer _timer = new(TimeProvider.System);
    private readonly nint _window;
    private readonly nint _icon;
    private readonly uint _taskbarCreated;
    private readonly HashSet<string> _loggedClasses = [];
    private Settings _settings;
    private bool _isBusy;

    public TrayApp(AppFiles files)
    {
        _files = files;
        _settings = files.ReadSettings();
        _current = this;
        _window = CreateWindow();
        _icon = NativeMethods.LoadImage(
            NativeMethods.GetModuleHandle(null),
            NativeMethods.ApplicationIcon,
            NativeMethods.ImageIcon,
            NativeMethods.GetSystemMetrics(NativeMethods.SmCxSmallIcon),
            NativeMethods.GetSystemMetrics(NativeMethods.SmCySmallIcon),
            0);
        if (_icon == 0)
            throw new Win32Exception();

        _taskbarCreated = NativeMethods.RegisterWindowMessage("TaskbarCreated");

        UpdateIcon(NativeMethods.NimAdd);
        _files.Log("started, " + _settings.Tip);

        // Last, because the timer of a half-started app could close the error message
        if (NativeMethods.SetTimer(_window, 1, CheckEveryMs, 0) == 0)
            throw new Win32Exception();
    }

    /// <summary>What went wrong while a message was handled. The program ends after it.</summary>
    public Exception? Failure { get; private set; }

    public void Dispose()
    {
        UpdateIcon(NativeMethods.NimDelete);
        NativeMethods.DestroyWindow(_window);
    }

    private static nint CreateWindow()
    {
        NativeMethods.RegisterWindowClass(ClassName, &WindowProcedure);
        nint window = NativeMethods.CreateWindowEx(
            NativeMethods.WsExToolWindow, ClassName, "UndimOLED", NativeMethods.WsPopup, 0, 0, 0, 0, 0, 0, NativeMethods.GetModuleHandle(null), 0);
        return window != 0 ? window : throw new Win32Exception();
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static nint WindowProcedure(nint window, uint message, nint wParam, nint lParam)
    {
        try
        {
            if (_current?.Handle(message, wParam, lParam) == true)
                return 0;
        }
        catch (Exception exception)
        {
            // An exception must not leave a method that Windows calls
            _current!.Failure ??= exception;
            NativeMethods.PostQuitMessage(1);
            return 0;
        }

        return NativeMethods.DefWindowProc(window, message, wParam, lParam);
    }

    private bool Handle(uint message, nint wParam, nint lParam)
    {
        switch (message)
        {
            case NativeMethods.WmTimer:
                Guard(Repeat);
                return true;
            case TrayMessage when (uint)lParam is NativeMethods.WmLeftButtonUp or NativeMethods.WmRightButtonUp:
                int command = 0;
                Guard(() => command = ShowMenu());
                RunCommand(command);
                return true;
            case NativeMethods.WmClose:
                NativeMethods.PostQuitMessage(0);
                return true;
            default:
                // Explorer started again, so the icon is gone
                if (message == _taskbarCreated)
                    UpdateIcon(NativeMethods.NimAdd);
                return false;
        }
    }

    private void RunCommand(int command)
    {
        if (command == ExitCommand)
        {
            NativeMethods.PostQuitMessage(0);
            return;
        }

        if (command == AutostartCommand)
        {
            Guard(ToggleAutostart);
            return;
        }

        // The flash range comes first: a flash pick must not read as a frequency
        if (command > FlashBase)
            Guard(() => PickFlash((FlashLength)(command - FlashBase)));
        else if (command > FrequencyBase)
            Guard(() => PickFrequency(command - FrequencyBase));
        else if (command > BrightnessBase)
            Guard(() => PickBrightness(command - BrightnessBase));
    }

    // A flash and the open menu handle messages too, so a timer tick during one is ignored.
    private void Guard(Action action)
    {
        if (_isBusy)
            return;

        _isBusy = true;
        try
        {
            action();
        }
        finally
        {
            _isBusy = false;
        }
    }

    private void ToggleAutostart()
    {
        bool on = !Autostart.IsOn();
        Autostart.Set(on);
        _files.Log(on ? "start with Windows on" : "start with Windows off");
    }

    private void PickBrightness(int percent)
    {
        _settings = _settings with { Brightness = percent };
        _files.SaveSettings(_settings);
        _files.Log($"brightness {percent}%");
        UpdateIcon(NativeMethods.NimModify);

        // A full-screen app keeps the screen to itself: the pick is only saved
        if (_timer.PickFlash(PauseReason()))
            Play();
    }

    private void PickFrequency(int minutes)
    {
        _settings = _settings with { Minutes = minutes };
        _files.SaveSettings(_settings);
        _files.Log($"frequency {minutes} min");
        UpdateIcon(NativeMethods.NimModify);
    }

    private void PickFlash(FlashLength flash)
    {
        _settings = _settings with { Flash = flash };
        _files.SaveSettings(_settings);
        _files.Log($"flash {_settings.FlashWord}");
        UpdateIcon(NativeMethods.NimModify);

        // A full-screen app keeps the screen to itself: the pick is only saved
        if (_timer.PickFlash(PauseReason()))
            Play();
    }

    private void Repeat()
    {
        if (!_timer.Tick(PauseReason(), _settings.Interval))
            return;

        LogFrontWindow();
        Play();
    }

    // Once per kind of window: shows which one it was when a repeat comes at a bad moment.
    private void LogFrontWindow()
    {
        // WPF adds the program's name and a new number for each window
        FrontWindow front = Desktop.GetFrontWindow();
        front = front with { ClassName = front.ClassName.Split('[')[0] };
        if (_loggedClasses.Add(front.ClassName))
            _files.Log($"repeat in front of {front}");
    }

    // Only a full-screen app stops a flash halfway. The other reasons can come and go
    // while you switch windows.
    private void Play()
    {
        int width = NativeMethods.GetSystemMetrics(NativeMethods.SmCxScreen);
        int height = NativeMethods.GetSystemMetrics(NativeMethods.SmCyScreen);
        new FlashPlayer(0, 0, width, height, () => PauseReason() != PauseRule.FullScreen, _settings.FadeTime).Play(_settings.Brightness / 100.0);
    }

    private static string? PauseReason()
    {
        FrontWindow front = Desktop.GetFrontWindow();

        // The menu puts the app's own hidden window in front, so it can hide a full-screen app.
        // Then judge the window at the middle of the screen instead.
        if (Desktop.IsOwnWindow(front))
            front = Desktop.GetScreenWindow();

        return PauseRule.Check(front, Desktop.GetUserState(), Desktop.GetIdleTime());
    }

    private int ShowMenu()
    {
        nint menu = NativeMethods.CreatePopupMenu();
        nint brightnessMenu = NativeMethods.CreatePopupMenu();
        nint frequencyMenu = NativeMethods.CreatePopupMenu();
        nint flashMenu = NativeMethods.CreatePopupMenu();
        try
        {
            foreach (int percent in Settings.BrightnessChoices)
            {
                NativeMethods.AppendMenu(brightnessMenu, 0, BrightnessBase + percent, $"{percent}%");
            }
            CheckRadio(brightnessMenu, BrightnessBase, Settings.BrightnessChoices, _settings.Brightness);
            NativeMethods.AppendMenu(menu, NativeMethods.MfPopup, brightnessMenu, $"Brightness: {_settings.Brightness}%");

            foreach (int minutes in Settings.MinuteChoices)
            {
                NativeMethods.AppendMenu(frequencyMenu, 0, FrequencyBase + minutes, $"{minutes} min");
            }
            CheckRadio(frequencyMenu, FrequencyBase, Settings.MinuteChoices, _settings.Minutes);
            NativeMethods.AppendMenu(menu, NativeMethods.MfPopup, frequencyMenu, $"Frequency: {_settings.Minutes} min");

            foreach (FlashLength flash in Enum.GetValues<FlashLength>())
            {
                NativeMethods.AppendMenu(flashMenu, 0, FlashBase + (int)flash, flash.ToString());
            }
            CheckRadio(flashMenu, FlashBase, FlashCommands, (int)_settings.Flash);
            NativeMethods.AppendMenu(menu, NativeMethods.MfPopup, flashMenu, $"Flash: {_settings.Flash}");

            NativeMethods.AppendMenu(menu, Autostart.IsOn() ? NativeMethods.MfChecked : 0, AutostartCommand, "Start with Windows");
            NativeMethods.AppendMenu(menu, NativeMethods.MfSeparator, 0, null);
            NativeMethods.AppendMenu(menu, 0, ExitCommand, "Exit");
            NativeMethods.GetCursorPos(out var mouse);

            // Without this the menu stays open after a click next to it
            NativeMethods.SetForegroundWindow(_window);
            return NativeMethods.TrackPopupMenu(
                menu, NativeMethods.TpmReturnCommand | NativeMethods.TpmRightButton, mouse.X, mouse.Y, 0, _window, 0);
        }
        finally
        {
            // DestroyMenu also destroys the submenus
            NativeMethods.DestroyMenu(menu);
        }
    }

    // One call puts the dot on the picked item and clears the others in the range; it never touches the item text.
    private static void CheckRadio(nint menu, int commandBase, int[] choices, int current)
    {
        if (!NativeMethods.CheckMenuRadioItem(
            menu, (uint)(commandBase + choices[0]), (uint)(commandBase + choices[^1]), (uint)(commandBase + current), 0))
        {
            throw new Win32Exception();
        }
    }

    private void UpdateIcon(uint action)
    {
        var data = new NativeMethods.NotifyIconData
        {
            Size = (uint)sizeof(NativeMethods.NotifyIconData),
            Window = _window,
            Id = 1,
            Flags = NativeMethods.NifMessage | NativeMethods.NifIcon | NativeMethods.NifTip,
            CallbackMessage = TrayMessage,
            Icon = _icon,
        };
        _settings.Tip.CopyTo(new Span<char>(data.Tip, NativeMethods.NotifyIconData.TipLength));
        NativeMethods.ShellNotifyIcon(action, data);
    }
}
