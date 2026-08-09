using CurrencyWidget.WinUI.Domain.Currencies;
using CurrencyWidget.WinUI.Domain.Settings;

namespace CurrencyWidget.WinUI.Infrastructure.Settings;

public static class WidgetSettingsNormalizer
{
    private static readonly int[] OldShowcaseDefault = { 840, 978, 985, 826 };

    public static WidgetSettings Normalize(WidgetSettings settings)
    {
        settings.Currencies ??= new List<int>(WidgetSettings.DefaultCurrencyCodes);

        if (settings.Currencies.SequenceEqual(OldShowcaseDefault))
        {
            settings.Currencies = new List<int>(WidgetSettings.DefaultCurrencyCodes);
            return settings;
        }

        var validCodes = settings.Currencies
            .Where(CurrencyCatalog.Known.ContainsKey)
            .Distinct()
            .ToList();

        settings.Currencies = validCodes.Count > 0
            ? validCodes
            : new List<int>(WidgetSettings.DefaultCurrencyCodes);

        return settings;
    }
}
