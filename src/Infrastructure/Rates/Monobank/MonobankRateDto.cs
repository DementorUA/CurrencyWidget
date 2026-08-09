using System.Text.Json.Serialization;

namespace CurrencyWidget.WinUI.Infrastructure.Rates.Monobank;

public sealed class MonobankRateDto
{
    [JsonPropertyName("currencyCodeA")]
    public int CurrencyCodeA { get; set; }

    [JsonPropertyName("currencyCodeB")]
    public int CurrencyCodeB { get; set; }

    [JsonPropertyName("rateBuy")]
    public decimal? RateBuy { get; set; }

    [JsonPropertyName("rateSell")]
    public decimal? RateSell { get; set; }
}
