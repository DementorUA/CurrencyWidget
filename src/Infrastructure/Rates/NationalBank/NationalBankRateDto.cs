using System.Text.Json.Serialization;

namespace CurrencyWidget.WinUI.Infrastructure.Rates.NationalBank;

public sealed class NationalBankRateDto
{
    [JsonPropertyName("r030")]
    public int R030 { get; set; }

    [JsonPropertyName("rate")]
    public decimal Rate { get; set; }

    [JsonPropertyName("cc")]
    public string? Cc { get; set; }
}
