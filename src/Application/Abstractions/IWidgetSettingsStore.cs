using CurrencyWidget.WinUI.Domain.Settings;

namespace CurrencyWidget.WinUI.Application.Abstractions;

public interface IWidgetSettingsStore
{
    WidgetSettings Load();
    void Save(WidgetSettings settings);
}
