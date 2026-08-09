using System.Runtime.InteropServices;
using Windows.Graphics;

namespace CurrencyWidget.WinUI.Platform.Windows;

public static partial class NativeCursor
{
    public static PointInt32 GetPosition()
    {
        GetCursorPos(out var point);
        return new PointInt32(point.X, point.Y);
    }

    private struct CursorPoint
    {
        public int X;
        public int Y;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out CursorPoint point);
}
