namespace CurrencyWidget.WinUI.Domain.Currencies;

public static class CurrencyCatalog
{
    public static readonly IReadOnlyDictionary<int, CurrencyInfo> Known = new Dictionary<int, CurrencyInfo>
    {
        [840] = new(840, "USD", "US Dollar"),
        [978] = new(978, "EUR", "Euro"),
        [826] = new(826, "GBP", "Pound Sterling"),
        [985] = new(985, "PLN", "Polish Zloty"),
        [756] = new(756, "CHF", "Swiss Franc"),
        [392] = new(392, "JPY", "Japanese Yen"),
        [203] = new(203, "CZK", "Czech Koruna"),
        [124] = new(124, "CAD", "Canadian Dollar"),
        [36] = new(36, "AUD", "Australian Dollar"),
        [752] = new(752, "SEK", "Swedish Krona"),
        [578] = new(578, "NOK", "Norwegian Krone"),
        [208] = new(208, "DKK", "Danish Krone"),
        [949] = new(949, "TRY", "Turkish Lira"),
        [156] = new(156, "CNY", "Chinese Yuan"),
        [376] = new(376, "ILS", "Israeli Shekel"),
        [348] = new(348, "HUF", "Hungarian Forint"),
        [946] = new(946, "RON", "Romanian Leu"),
        [398] = new(398, "KZT", "Kazakhstani Tenge"),
        [51] = new(51, "AMD", "Armenian Dram"),
        [268] = new(268, "GEL", "Georgian Lari"),
        [352] = new(352, "ISK", "Icelandic Krona"),
        [710] = new(710, "ZAR", "South African Rand")
    };

    public static IReadOnlyList<CurrencyInfo> Resolve(IEnumerable<int> codes)
    {
        return codes
            .Where(Known.ContainsKey)
            .Distinct()
            .Select(code => Known[code])
            .ToArray();
    }
}
