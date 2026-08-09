using CurrencyWidget.WinUI.Domain.Rates;

namespace CurrencyWidget.WinUI.Application.Abstractions;

public interface IMarketRateProvider
{
    Task<IReadOnlyList<BankExchangeRate>> GetRatesAsync(CancellationToken cancellationToken = default);
}
