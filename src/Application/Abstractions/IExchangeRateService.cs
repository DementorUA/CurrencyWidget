using CurrencyWidget.WinUI.Domain.Rates;

namespace CurrencyWidget.WinUI.Application.Abstractions;

public interface IExchangeRateService
{
    Task<IReadOnlyList<CurrencyRateSnapshot>> GetRatesAsync(
        IEnumerable<int> currencyCodes,
        CancellationToken cancellationToken = default);
}
