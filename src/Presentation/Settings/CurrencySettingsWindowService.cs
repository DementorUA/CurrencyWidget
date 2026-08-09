using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Settings;

namespace CurrencyWidget.WinUI.Presentation.Settings;

public sealed class CurrencySettingsWindowService : ICurrencySettingsWindowService
{
    private readonly ICurrencySelectionService currencies;
    private readonly IWidgetSettingsStore settingsStore;
    private CurrencySettingsWindow? activeWindow;

    public CurrencySettingsWindowService(ICurrencySelectionService currencies, IWidgetSettingsStore settingsStore)
    {
        this.currencies = currencies;
        this.settingsStore = settingsStore;
    }

    public void Show(Window owner, WidgetSettings settings, Func<Task> savedCallback)
    {
        if (activeWindow is not null)
        {
            activeWindow.Activate();
            return;
        }

        activeWindow = new CurrencySettingsWindow(
            owner,
            currencies.GetAvailableCurrencies(),
            settings.Currencies,
            selectedCodes =>
            {
                currencies.ApplySelection(settings, selectedCodes);
                settingsStore.Save(settings);
                return savedCallback();
            });

        activeWindow.Closed += (_, _) => activeWindow = null;
        activeWindow.Activate();
    }
}
