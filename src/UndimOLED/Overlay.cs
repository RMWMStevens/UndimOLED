using System.ComponentModel;
using System.Runtime.InteropServices;

namespace UndimOLED;

/// <summary>A window on top of everything that lets clicks through and never takes the focus.</summary>
internal sealed unsafe class Overlay : IDisposable
{
    private const string ClassName = "UndimOLED.Overlay";
    private readonly nint _window;

    static Overlay()
    {
        fixed (char* name = ClassName)
        {
            var windowClass = new NativeMethods.WindowClass
            {
                Size = (uint)sizeof(NativeMethods.WindowClass),
                WindowProcedure = &NativeMethods.DefaultWindowProcedure,
                Instance = NativeMethods.GetModuleHandle(null),
                ClassName = name,
            };
            if (NativeMethods.RegisterClassEx(windowClass) == 0)
                throw new Win32Exception();
        }
    }

    private Overlay(int x, int y, int width, int height, Func<int, int, uint> pixel)
    {
        const uint ExtendedStyle = NativeMethods.WsExLayered | NativeMethods.WsExTransparent
            | NativeMethods.WsExNoActivate | NativeMethods.WsExToolWindow | NativeMethods.WsExTopmost;
        _window = NativeMethods.CreateWindowEx(
            ExtendedStyle, ClassName, null, NativeMethods.WsPopup, x, y, width, height, 0, 0, NativeMethods.GetModuleHandle(null), 0);
        if (_window == 0)
            throw new Win32Exception();

        try
        {
            SetPicture(width, height, pixel);
        }
        catch
        {
            Dispose();
            throw;
        }

        NativeMethods.ShowWindow(_window, NativeMethods.SwShowNoActivate);
    }

    /// <summary>Opens an invisible white overlay. SetStrength(255) gives it the asked opacity.</summary>
    public static Overlay White(int x, int y, int width, int height, double opacity) =>
        // White with opacity a is stored as a in all four channels
        new(x, y, width, height, (column, row) => WhitePattern.Alpha(opacity, column, row) * 0x01010101u);

    /// <summary>Opens an invisible overlay in one grey.</summary>
    public static Overlay Solid(int x, int y, int width, int height, byte grey) =>
        new(x, y, width, height, (_, _) => 0xFF000000u | grey * 0x010101u);

    public void SetStrength(byte strength)
    {
        var blend = NativeMethods.BlendFunction.WithStrength(strength);
        if (!NativeMethods.UpdateLayeredWindow(_window, 0, null, null, 0, null, 0, &blend, NativeMethods.UlwAlpha))
            throw new Win32Exception();
    }

    public void MoveTo(int x, int y) =>
        NativeMethods.SetWindowPos(_window, 0, x, y, 0, 0, NativeMethods.SwpNoSize | NativeMethods.SwpNoZOrder | NativeMethods.SwpNoActivate);

    public void Dispose() => NativeMethods.DestroyWindow(_window);

    // The picture repeats every 8 pixels, so 8 rows are drawn and the rest is copied.
    private void SetPicture(int width, int height, Func<int, int, uint> pixel)
    {
        var header = new NativeMethods.BitmapHeader
        {
            Size = (uint)sizeof(NativeMethods.BitmapHeader),
            Width = width,
            Height = height,
            Planes = 1,
            BitCount = 32,
        };
        uint* bits;
        nint bitmap = NativeMethods.CreateDIBSection(0, header, 0, &bits, 0, 0);
        if (bitmap == 0)
            throw new Win32Exception();

        nint context = NativeMethods.CreateCompatibleDC(0);
        nint previous = NativeMethods.SelectObject(context, bitmap);
        try
        {
            for (int row = 0; row < height; row++)
            {
                var target = new Span<uint>(bits + (long)row * width, width);
                if (row >= WhitePattern.Size)
                {
                    new Span<uint>(bits + (long)(row % WhitePattern.Size) * width, width).CopyTo(target);
                    continue;
                }

                for (int column = 0; column < width; column++)
                {
                    target[column] = pixel(column % WhitePattern.Size, row);
                }
            }

            var size = new NativeMethods.Point { X = width, Y = height };
            var source = new NativeMethods.Point();
            var blend = NativeMethods.BlendFunction.WithStrength(0);
            if (!NativeMethods.UpdateLayeredWindow(_window, 0, null, &size, context, &source, 0, &blend, NativeMethods.UlwAlpha))
                throw new Win32Exception();
        }
        finally
        {
            NativeMethods.SelectObject(context, previous);
            NativeMethods.DeleteDC(context);
            NativeMethods.DeleteObject(bitmap);
        }
    }
}
