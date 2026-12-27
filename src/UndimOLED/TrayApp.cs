using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UndimOLED;

/// <summary>The tray icon, its menu, the two hotkeys and the automatic repeat.</summary>
internal sealed unsafe class TrayApp : IDisposable
{
    private const string ClassName = "UndimOLED.Tray";
    private const uint TrayMessage = NativeMethods.WmApp + 1;
    private const int TryKey = 1, WorkedKey = 2, ExitCommand = 3;
    private const uint CheckEveryMs = 5000;

    // Windows calls a static method, so it needs a way back to this object
    private static TrayApp? _current;

    private readonly AppFiles _files;
    private readonly StepPicker _picker;
    private readonly nint _window;
    private readonly nint _icon;
    private readonly uint _taskbarCreated;
    private readonly HashSet<string> _loggedClasses = [];
    private bool _isBusy, _isLocked;

    public TrayApp(AppFiles files)
    {
        _files = files;
        _picker = new StepPicker(TimeProvider.System, files.ReadStep());
        _current = this;
        _window = CreateWindow();
        _icon = NativeMethods.LoadIcon(NativeMethods.GetModuleHandle(null), NativeMethods.ApplicationIcon);
        _taskbarCreated = NativeMethods.RegisterWindowMessage("TaskbarCreated");

        const uint Modifiers = NativeMethods.ModControl | NativeMethods.ModAlt | NativeMethods.ModNoRepeat;
        if (!NativeMethods.RegisterHotKey(_window, TryKey, Modifiers, NativeMethods.VkF9)
            || !NativeMethods.RegisterHotKey(_window, WorkedKey, Modifiers, NativeMethods.VkF10))
        {
            throw new InvalidOperationException("Another program uses Ctrl+Alt+F9 or Ctrl+Alt+F10. Close that program and start UndimOLED again.");
        }

        if (!NativeMethods.WTSRegisterSessionNotification(_window, 0)
            || NativeMethods.SetTimer(_window, 1, CheckEveryMs, 0) == 0)
        {
            throw new Win32Exception();
        }

        UpdateIcon(NativeMethods.NimAdd);
        _files.Log("started, " + State);
    }

    /// <summary>What went wrong while a message was handled. The program ends after it.</summary>
    public Exception? Failure { get; private set; }

    private string State => _picker.Saved is { } saved ? $"repeats step {saved + 1}" : "waits for a dim";

    public void Dispose()
    {
        UpdateIcon(NativeMethods.NimDelete);
        NativeMethods.DestroyWindow(_window);
    }

    private static nint CreateWindow()
    {
        nint instance = NativeMethods.GetModuleHandle(null);
        fixed (char* name = ClassName)
        {
            var windowClass = new NativeMethods.WindowClass
            {
                Size = (uint)sizeof(NativeMethods.WindowClass),
                WindowProcedure = &WindowProcedure,
                Instance = instance,
                ClassName = name,
            };
            if (NativeMethods.RegisterClassEx(windowClass) == 0)
                throw new Win32Exception();
        }

        nint window = NativeMethods.CreateWindowEx(
            NativeMethods.WsExToolWindow, ClassName, "UndimOLED", NativeMethods.WsPopup, 0, 0, 0, 0, 0, 0, instance, 0);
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
            case NativeMethods.WmHotKey:
                RunCommand((int)wParam);
                return true;
            case NativeMethods.WmTimer:
                Guard(Repeat);
                return true;
            case TrayMessage when (uint)lParam is NativeMethods.WmLeftButtonUp or NativeMethods.WmRightButtonUp:
                int command = 0;
                Guard(() => command = ShowMenu());
                RunCommand(command);
                return true;
            case NativeMethods.WmSessionChange:
                _isLocked = wParam == NativeMethods.WtsSessionLock || (_isLocked && wParam != NativeMethods.WtsSessionUnlock);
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
        switch (command)
        {
            case TryKey:
                Guard(TryNext);
                break;
            case WorkedKey:
                Guard(Worked);
                break;
            case ExitCommand:
                NativeMethods.PostQuitMessage(0);
                break;
        }
    }

    // A step and the open menu handle messages too, so a key press or a timer tick during one is ignored.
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

    private void TryNext()
    {
        if (PauseReason() == PauseRule.FullScreen)
        {
            _files.Log("Ctrl+Alt+F9 ignored: " + PauseRule.FullScreen);
            return;
        }

        // Shows whether the time between two repeats is too long
        string since = _picker.SinceLastRun is { } time ? $", {(int)time.TotalSeconds} s after the last step or repeat" : "";
        int step = _picker.Next();
        bool finished = Play(step, fade: false, () => PauseReason() != PauseRule.FullScreen);
        _picker.PressDone();
        _files.Log($"step {step + 1}: {Step.All[step].Name}{since}{(finished ? "" : ", stopped halfway")}");
    }

    private void Worked()
    {
        if (!_picker.Confirm())
        {
            _files.Log("Ctrl+Alt+F10 pressed before any step");
            return;
        }

        int step = _picker.Saved!.Value;
        _files.SaveStep(step);
        _files.Log($"WORKED: step {step + 1}: {Step.All[step].Name}");
        UpdateIcon(NativeMethods.NimModify);
    }

    private void Repeat()
    {
        if (!_picker.RepeatIsDue || PauseReason() is not null)
            return;

        LogFrontWindow();
        Play(_picker.Saved!.Value, fade: true, () => PauseReason() is null);
        _picker.RunDone();
    }

    // Once per kind of window: shows which one it was when a repeat comes at a bad moment.
    private void LogFrontWindow()
    {
        FrontWindow front = Desktop.GetFrontWindow();
        if (_loggedClasses.Add(front.ClassName))
            _files.Log($"repeat in front of {front}");
    }

    private static bool Play(int step, bool fade, Func<bool> mayContinue)
    {
        int width = NativeMethods.GetSystemMetrics(NativeMethods.SmCxScreen);
        int height = NativeMethods.GetSystemMetrics(NativeMethods.SmCyScreen);
        return new StepPlayer(0, 0, width, height, mayContinue).Play(Step.All[step], fade);
    }

    private string? PauseReason() =>
        PauseRule.Check(Desktop.GetFrontWindow(), Desktop.WindowsSaysFullScreen(), _isLocked, Desktop.GetIdleTime());

    private int ShowMenu()
    {
        nint menu = NativeMethods.CreatePopupMenu();
        try
        {
            NativeMethods.AppendMenu(menu, 0, TryKey, "Screen is dim: try the next step\tCtrl+Alt+F9");
            NativeMethods.AppendMenu(menu, 0, WorkedKey, "That step worked\tCtrl+Alt+F10");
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
            NativeMethods.DestroyMenu(menu);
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
        ("UndimOLED: " + State).CopyTo(new Span<char>(data.Tip, NativeMethods.NotifyIconData.TipLength));
        NativeMethods.ShellNotifyIcon(action, data);
    }
}
