using CurrencyWidget.WinUI.Domain.Settings;
using Microsoft.UI.Xaml.Media;

namespace CurrencyWidget.WinUI.Application.Abstractions;

public interface IWidgetAppearanceService
{
    void Apply(Window window, WidgetSettings settings);
    Brush CreateSurfaceBrush(WidgetSettings settings);
    Brush CreateWindowBrush(WidgetSettings settings);
}
