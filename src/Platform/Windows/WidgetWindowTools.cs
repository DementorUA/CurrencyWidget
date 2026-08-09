using CurrencyWidget.WinUI.Domain.Settings;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Windows.Graphics;
using WinRT.Interop;

namespace CurrencyWidget.WinUI.Platform.Windows;

public static partial class WidgetWindowTools
{
    public static AppWindow GetAppWindow(Window window)
    {
        var hwnd = WindowNative.GetWindowHandle(window);
        var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
        return AppWindow.GetFromWindowId(windowId);
    }

    public static void ConfigureAsWidget(Window window, WidgetSettings settings)
    {
        var hwnd = WindowNative.GetWindowHandle(window);
        var appWindow = GetAppWindow(window);

        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.SetBorderAndTitleBar(false, false);
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
        }

        appWindow.MoveAndResize(new RectInt32(settings.X, settings.Y, settings.Width, settings.Height));

        var style = GetWindowLongPtr(hwnd, GwlStyle).ToInt64();
        style &= ~WsCaption;
        style &= ~WsBorder;
        style &= ~WsThickFrame;
        SetWindowLongPtr(hwnd, GwlStyle, new IntPtr(style));

        var exStyle = GetWindowLongPtr(hwnd, GwlExStyle).ToInt64();
        exStyle |= WsExToolWindow;
        exStyle &= ~WsExAppWindow;
        SetWindowLongPtr(hwnd, GwlExStyle, new IntPtr(exStyle));

        ApplyBorderlessDwmChrome(hwnd, cornerPreference: DwmwcpRound, extendGlass: false, logger: null);
        NotifyFrameChanged(hwnd);
    }

    public static void CaptureBounds(Window window, WidgetSettings settings)
    {
        var appWindow = GetAppWindow(window);
        settings.X = appWindow.Position.X;
        settings.Y = appWindow.Position.Y;
        settings.Width = appWindow.Size.Width;
        settings.Height = appWindow.Size.Height;
    }

    public static void Resize(Window window, int width, int height)
    {
        GetAppWindow(window).Resize(new SizeInt32(width, height));
    }

    public static void Move(Window window, PointInt32 position)
    {
        GetAppWindow(window).Move(position);
    }
}
