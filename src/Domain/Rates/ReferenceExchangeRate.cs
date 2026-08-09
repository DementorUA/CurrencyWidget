namespace CurrencyWidget.WinUI.Domain.Rates;

public sealed record ReferenceExchangeRate(
    int CurrencyCode,
    decimal Rate,
    decimal? PreviousRate,
    DateTimeOffset UpdatedAt)
{
    public CurrencyTrend Trend => CurrencyTrend.From(Rate, PreviousRate);
}
