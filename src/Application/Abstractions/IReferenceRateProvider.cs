using CurrencyWidget.WinUI.Domain.Rates;

namespace CurrencyWidget.WinUI.Application.Abstractions;

public interface IReferenceRateProvider
{
    Task<IReadOnlyDictionary<int, ReferenceExchangeRate>> GetRatesAsync(
        IEnumerable<int> currencyCodes,
        CancellationToken cancellationToken = default);
}
