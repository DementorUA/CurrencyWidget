namespace CurrencyWidget.WinUI.Domain.Rates;

public sealed record CurrencyRateSnapshot(
    int CurrencyCode,
    decimal Rate,
    CurrencyTrend Trend,
    DateTimeOffset UpdatedAt);
