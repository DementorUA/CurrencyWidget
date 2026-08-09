using CurrencyWidget.WinUI.Domain.Settings;

namespace CurrencyWidget.WinUI.Application.Abstractions;

public interface ICurrencySettingsWindowService
{
    void Show(Window owner, WidgetSettings settings, Func<Task> savedCallback);
}
