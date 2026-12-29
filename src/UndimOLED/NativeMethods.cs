using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UndimOLED;

/// <summary>The Windows calls and constants, with the names of the Windows documentation.</summary>
internal static unsafe partial class NativeMethods
{
    public const uint WmClose = 0x10, WmQuit = 0x12, WmTimer = 0x113, WmLeftButtonUp = 0x202, WmRightButtonUp = 0x205;
    public const uint WmApp = 0x8000;
    public const uint PmRemove = 1;

    public const uint WsPopup = 0x80000000;
    public const nint WsCaption = 0xC00000, WsMaximize = 0x1000000;
    public const int GwlStyle = -16;
    public const uint WsExTopmost = 0x8, WsExTransparent = 0x20, WsExToolWindow = 0x80;
    public const uint WsExLayered = 0x80000, WsExNoActivate = 0x8000000;
    public const int SwShowNoActivate = 4;
    public const uint UlwAlpha = 2;
    public const int SmCxScreen = 0, SmCyScreen = 1, SmCxSmallIcon = 49, SmCySmallIcon = 50;
    public const uint MonitorDefaultToNearest = 2;

    public const uint NimAdd = 0, NimModify = 1, NimDelete = 2;
    public const uint NifMessage = 1, NifIcon = 2, NifTip = 4;
    // The number the C# compiler gives the program's own icon
    public const nint ApplicationIcon = 32512;
    public const uint ImageIcon = 1;
    public const uint MfChecked = 8, MfPopup = 0x10, MfSeparator = 0x800, TpmRightButton = 2, TpmReturnCommand = 0x100;
    public const uint MiimState = 1, MiimFType = 0x100, MftRadioCheck = 0x200, MfsChecked = 8, MfsUnchecked = 0;
    public const uint MbIconError = 0x10;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    public static nint DefaultWindowProcedure(nint window, uint message, nint wParam, nint lParam) =>
        DefWindowProc(window, message, wParam, lParam);

    /// <summary>Registers a kind of window. The class needs a name of its own.</summary>
    public static void RegisterWindowClass(string className, delegate* unmanaged[Stdcall]<nint, uint, nint, nint, nint> windowProcedure)
    {
        fixed (char* name = className)
        {
            var windowClass = new WindowClass
            {
                Size = (uint)sizeof(WindowClass),
                WindowProcedure = windowProcedure,
                Instance = GetModuleHandle(null),
                ClassName = name,
            };
            if (RegisterClassEx(windowClass) == 0)
                throw new Win32Exception();
        }
    }

    /// <summary>Marks an item as one of a chosen-one list: a dot at the checked item, not a tick.
    /// Uses MIIM_FTYPE: the legacy MIIM_TYPE clears the item text.</summary>
    public static void SetRadioCheck(nint menu, uint id, bool isChecked)
    {
        var info = new MenuItemInfo
        {
            Size = (uint)sizeof(MenuItemInfo),
            Mask = MiimState | MiimFType,
            Type = MftRadioCheck,
            State = isChecked ? MfsChecked : MfsUnchecked,
        };
        if (!SetMenuItemInfo(menu, id, false, in info))
            throw new Win32Exception();
    }

    [LibraryImport("kernel32", EntryPoint = "GetModuleHandleW", StringMarshalling = StringMarshalling.Utf16)]
    public static partial nint GetModuleHandle(string? name);

    [LibraryImport("user32", EntryPoint = "RegisterClassExW", SetLastError = true)]
    public static partial ushort RegisterClassEx(in WindowClass windowClass);

    [LibraryImport("user32", EntryPoint = "CreateWindowExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial nint CreateWindowEx(
        uint extendedStyle, string className, string? title, uint style, int x, int y, int width, int height, nint parent, nint menu, nint instance, nint data);

    [LibraryImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DestroyWindow(nint window);

    [LibraryImport("user32", EntryPoint = "DefWindowProcW")]
    public static partial nint DefWindowProc(nint window, uint message, nint wParam, nint lParam);

    [LibraryImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool ShowWindow(nint window, int command);

    [LibraryImport("user32", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool UpdateLayeredWindow(
        nint window, nint screenContext, Point* position, Point* size, nint sourceContext, Point* source, uint colorKey, BlendFunction* blend, uint flags);

    [LibraryImport("user32", EntryPoint = "GetMessageW")]
    public static partial int GetMessage(out Message message, nint window, uint first, uint last);

    [LibraryImport("user32", EntryPoint = "PeekMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool PeekMessage(out Message message, nint window, uint first, uint last, uint remove);

    [LibraryImport("user32", EntryPoint = "DispatchMessageW")]
    public static partial nint DispatchMessage(in Message message);

    [LibraryImport("user32")]
    public static partial void PostQuitMessage(int exitCode);

    [LibraryImport("user32", EntryPoint = "RegisterWindowMessageW", StringMarshalling = StringMarshalling.Utf16)]
    public static partial uint RegisterWindowMessage(string name);

    [LibraryImport("user32", SetLastError = true)]
    public static partial nint SetTimer(nint window, nint id, uint milliseconds, nint callback);

    [LibraryImport("user32", EntryPoint = "LoadImageW", SetLastError = true)]
    public static partial nint LoadImage(nint instance, nint name, uint type, int width, int height, uint flags);

    [LibraryImport("shell32", EntryPoint = "Shell_NotifyIconW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool ShellNotifyIcon(uint action, in NotifyIconData data);

    [LibraryImport("user32")]
    public static partial nint CreatePopupMenu();

    [LibraryImport("user32", EntryPoint = "AppendMenuW", StringMarshalling = StringMarshalling.Utf16)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool AppendMenu(nint menu, uint flags, nint id, string? text);

    [LibraryImport("user32")]
    public static partial int TrackPopupMenu(nint menu, uint flags, int x, int y, int reserved, nint window, nint area);

    [LibraryImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DestroyMenu(nint menu);

    [LibraryImport("user32", EntryPoint = "SetMenuItemInfoW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool SetMenuItemInfo(nint menu, uint item, [MarshalAs(UnmanagedType.Bool)] bool byPosition, in MenuItemInfo info);

    [LibraryImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool GetCursorPos(out Point point);

    [LibraryImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool SetForegroundWindow(nint window);

    [LibraryImport("user32", EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16)]
    public static partial int MessageBox(nint window, string text, string title, uint type);

    [LibraryImport("user32")]
    public static partial int GetSystemMetrics(int index);

    [LibraryImport("user32")]
    public static partial nint GetForegroundWindow();

    [LibraryImport("user32", EntryPoint = "GetClassNameW")]
    public static partial int GetClassName(nint window, char* name, int maxLength);

    [LibraryImport("user32", EntryPoint = "GetWindowLongPtrW")]
    public static partial nint GetWindowLongPtr(nint window, int index);

    [LibraryImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool GetWindowRect(nint window, out Rectangle area);

    [LibraryImport("user32")]
    public static partial nint MonitorFromWindow(nint window, uint flags);

    [LibraryImport("user32", EntryPoint = "GetMonitorInfoW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool GetMonitorInfo(nint monitor, ref MonitorInfo info);

    [LibraryImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool GetLastInputInfo(ref LastInput input);

    [LibraryImport("shell32")]
    public static partial int SHQueryUserNotificationState(out UserState state);

    [LibraryImport("dwmapi")]
    public static partial int DwmFlush();

    [LibraryImport("gdi32", SetLastError = true)]
    public static partial nint CreateDIBSection(nint context, in BitmapHeader header, uint usage, uint** bits, nint section, uint offset);

    [LibraryImport("gdi32")]
    public static partial nint CreateCompatibleDC(nint context);

    [LibraryImport("gdi32")]
    public static partial nint SelectObject(nint context, nint item);

    [LibraryImport("gdi32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeleteDC(nint context);

    [LibraryImport("gdi32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeleteObject(nint item);

    public struct Point
    {
        public int X, Y;
    }

    public struct Rectangle
    {
        public int Left, Top, Right, Bottom;
    }

    public struct Message
    {
        public nint Window;
        public uint Id;
        public nint WParam, LParam;
        public uint Time;
        public Point Mouse;
    }

    public struct LastInput
    {
        public uint Size, Time;
    }

    public struct MonitorInfo
    {
        public uint Size;
        public Rectangle Screen, WorkArea;
        public uint Flags;
    }

    public struct WindowClass
    {
        public uint Size, Style;
        public delegate* unmanaged[Stdcall]<nint, uint, nint, nint, nint> WindowProcedure;
        public int ClassExtra, WindowExtra;
        public nint Instance, Icon, Cursor, Background;
        public char* MenuName, ClassName;
        public nint SmallIcon;
    }

    public struct BlendFunction
    {
        public byte Operation, Flags, Strength, Format;

        /// <summary>Uses the opacity of each pixel, times the strength.</summary>
        public static BlendFunction WithStrength(byte strength) => new() { Strength = strength, Format = 1 };
    }

    public struct BitmapHeader
    {
        public uint Size;
        public int Width, Height;
        public ushort Planes, BitCount;
        public uint Compression, ImageSize;
        public int PixelsPerMeterX, PixelsPerMeterY;
        public uint ColorsUsed, ColorsImportant;
    }

    public struct MenuItemInfo
    {
        public uint Size, Mask, Type, State, Id;
        public nint SubMenu, CheckedBitmap, UncheckedBitmap, ItemData, Text;
        public uint TextLength;
        public nint Bitmap;
    }

    public struct NotifyIconData
    {
        public const int TipLength = 128;

        public uint Size;
        public nint Window;
        public uint Id, Flags, CallbackMessage;
        public nint Icon;
        public fixed char Tip[TipLength];
        public uint State, StateMask;
        public fixed char Info[256];
        public uint Version;
        public fixed char InfoTitle[64];
        public uint InfoFlags;
        public Guid Item;
        public nint BalloonIcon;
    }
}
