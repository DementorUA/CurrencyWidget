using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Settings;
using CurrencyWidget.WinUI.Platform.Windows;
using CurrencyWidget.WinUI.Presentation.Theme;
using Microsoft.UI.Xaml.Media;

namespace CurrencyWidget.WinUI.Presentation.Appearance;

public sealed class WidgetAppearanceService : IWidgetAppearanceService
{
    private readonly IWidgetLogger logger;

    public WidgetAppearanceService(IWidgetLogger logger)
    {
        this.logger = logger;
    }

    public void Apply(Window window, WidgetSettings settings)
    {
        switch (settings.BackgroundMode)
        {
            case WidgetBackgroundMode.Transparent:
                window.SystemBackdrop = null;
                WidgetWindowTools.ApplyTransparentWindow(window, logger);
                break;
            case WidgetBackgroundMode.Acrylic:
                window.SystemBackdrop = new DesktopAcrylicBackdrop();
                WidgetWindowTools.ApplyAcrylicWindow(window, logger);
                break;
            case WidgetBackgroundMode.Dark:
                window.SystemBackdrop = null;
                WidgetWindowTools.ApplyDarkWindow(window, logger);
                break;
        }
    }

    public Brush CreateSurfaceBrush(WidgetSettings settings)
    {
        return settings.BackgroundMode switch
        {
            WidgetBackgroundMode.Transparent => new SolidColorBrush(WidgetAppearancePreset.TransparentSurface),
            WidgetBackgroundMode.Acrylic => new SolidColorBrush(WidgetAppearancePreset.AcrylicSurface),
            WidgetBackgroundMode.Dark => new SolidColorBrush(WidgetAppearancePreset.DarkSurface),
            _ => new SolidColorBrush(WidgetTheme.Transparent)
        };
    }

    public Brush CreateWindowBrush(WidgetSettings settings)
    {
        return new SolidColorBrush(WidgetTheme.Transparent);
    }
}
