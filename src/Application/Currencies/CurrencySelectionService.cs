using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Currencies;
using CurrencyWidget.WinUI.Domain.Settings;

namespace CurrencyWidget.WinUI.Application.Currencies;

public sealed class CurrencySelectionService : ICurrencySelectionService
{
    public IReadOnlyList<CurrencyInfo> GetAvailableCurrencies()
    {
        return CurrencyCatalog.Known.Values
            .OrderBy(currency => currency.Alpha)
            .ToArray();
    }

    public IReadOnlyList<CurrencyInfo> GetVisibleCurrencies(WidgetSettings settings)
    {
        var codes = Normalize(settings.Currencies);
        return CurrencyCatalog.Resolve(codes);
    }

    public void ApplySelection(WidgetSettings settings, IEnumerable<int> currencyCodes)
    {
        settings.Currencies = Normalize(currencyCodes).ToList();
    }

    private static IReadOnlyList<int> Normalize(IEnumerable<int>? currencyCodes)
    {
        var validCodes = (currencyCodes ?? WidgetSettings.DefaultCurrencyCodes)
            .Where(CurrencyCatalog.Known.ContainsKey)
            .Distinct()
            .ToArray();

        return validCodes.Length > 0 ? validCodes : WidgetSettings.DefaultCurrencyCodes;
    }
}
