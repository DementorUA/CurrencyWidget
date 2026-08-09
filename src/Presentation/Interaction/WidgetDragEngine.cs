using CurrencyWidget.WinUI.Domain.Settings;
using CurrencyWidget.WinUI.Platform.Windows;
using Microsoft.UI.Xaml.Input;
using Windows.Graphics;

namespace CurrencyWidget.WinUI.Presentation.Interaction;

public sealed class WidgetDragEngine
{
    private const double DragThreshold = 4;

    private readonly FrameworkElement dragSurface;
    private readonly Window window;
    private readonly WidgetSettings settings;
    private readonly Action saveBounds;

    private bool isPointerDown;
    private bool hasMovedWindow;
    private PointInt32 startCursorPosition;
    private PointInt32 startWindowPosition;

    public WidgetDragEngine(
        FrameworkElement dragSurface,
        Window window,
        WidgetSettings settings,
        Action saveBounds)
    {
        this.dragSurface = dragSurface;
        this.window = window;
        this.settings = settings;
        this.saveBounds = saveBounds;
    }

    public void OnPointerPressed(PointerRoutedEventArgs e)
    {
        if (settings.Locked)
            return;

        var point = e.GetCurrentPoint(dragSurface);
        if (!point.Properties.IsLeftButtonPressed)
            return;

        isPointerDown = true;
        hasMovedWindow = false;
        startCursorPosition = NativeCursor.GetPosition();
        startWindowPosition = WidgetWindowTools.GetAppWindow(window).Position;
        dragSurface.CapturePointer(e.Pointer);
        e.Handled = true;
    }

    public void OnPointerMoved(PointerRoutedEventArgs e)
    {
        if (!isPointerDown || settings.Locked)
            return;

        var point = e.GetCurrentPoint(dragSurface);
        if (!point.Properties.IsLeftButtonPressed)
        {
            Finish(e, save: hasMovedWindow);
            return;
        }

        var cursorPosition = NativeCursor.GetPosition();
        var deltaX = cursorPosition.X - startCursorPosition.X;
        var deltaY = cursorPosition.Y - startCursorPosition.Y;
        if (Math.Abs(deltaX) < DragThreshold && Math.Abs(deltaY) < DragThreshold)
            return;

        hasMovedWindow = true;
        WidgetWindowTools.Move(window, new PointInt32(
            startWindowPosition.X + deltaX,
            startWindowPosition.Y + deltaY));
        e.Handled = true;
    }

    public void OnPointerReleased(PointerRoutedEventArgs e)
    {
        Finish(e, save: hasMovedWindow);
    }

    public void OnPointerCanceled(PointerRoutedEventArgs e)
    {
        Finish(e, save: hasMovedWindow);
    }

    public void OnPointerCaptureLost(PointerRoutedEventArgs e)
    {
        isPointerDown = false;
        hasMovedWindow = false;
        e.Handled = true;
    }

    private void Finish(PointerRoutedEventArgs e, bool save)
    {
        if (!isPointerDown)
            return;

        isPointerDown = false;
        dragSurface.ReleasePointerCapture(e.Pointer);

        if (save)
            saveBounds();

        hasMovedWindow = false;
        e.Handled = true;
    }
}
