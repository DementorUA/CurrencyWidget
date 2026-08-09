using Microsoft.UI;
using Microsoft.UI.Windowing;
using Windows.Graphics;
using WinRT.Interop;

namespace CurrencyWidget.WinUI.Platform.Windows;

public static partial class WidgetWindowTools
{
    public static void PlaceNearOwner(Window window, Window owner, int width, int height, int gap = 14)
    {
        var ownerAppWindow = GetAppWindow(owner);
        var targetAppWindow = GetAppWindow(window);
        var ownerHwnd = WindowNative.GetWindowHandle(owner);
        var ownerWindowId = Win32Interop.GetWindowIdFromWindow(ownerHwnd);
        var displayArea = DisplayArea.GetFromWindowId(ownerWindowId, DisplayAreaFallback.Nearest);
        var workArea = displayArea.WorkArea;

        targetAppWindow.Resize(new SizeInt32(width, height));

        var right = ownerAppWindow.Position.X + ownerAppWindow.Size.Width + gap;
        var left = ownerAppWindow.Position.X - width - gap;
        var x = right + width <= workArea.X + workArea.Width ? right : left;
        var y = ownerAppWindow.Position.Y + 8;

        x = Math.Clamp(x, workArea.X + gap, workArea.X + workArea.Width - width - gap);
        y = Math.Clamp(y, workArea.Y + gap, workArea.Y + workArea.Height - height - gap);

        targetAppWindow.Move(new PointInt32(x, y));
    }
}
