using CurrencyWidget.WinUI.Domain.Currencies;
using CurrencyWidget.WinUI.Domain.Settings;

namespace CurrencyWidget.WinUI.Application.Abstractions;

public interface ICurrencySelectionService
{
    IReadOnlyList<CurrencyInfo> GetAvailableCurrencies();
    IReadOnlyList<CurrencyInfo> GetVisibleCurrencies(WidgetSettings settings);
    void ApplySelection(WidgetSettings settings, IEnumerable<int> currencyCodes);
}
