namespace CurrencyWidget.WinUI.Domain.Rates;

public sealed record BankExchangeRate(
    int CurrencyCodeA,
    int CurrencyCodeB,
    decimal? RateBuy,
    decimal? RateSell);
