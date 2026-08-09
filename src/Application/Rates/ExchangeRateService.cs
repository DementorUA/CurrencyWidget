using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Rates;

namespace CurrencyWidget.WinUI.Application.Rates;

public sealed class ExchangeRateService : IExchangeRateService
{
    private const int HryvniaCode = 980;

    private readonly IMarketRateProvider marketRates;
    private readonly IReferenceRateProvider referenceRates;

    public ExchangeRateService(IMarketRateProvider marketRates, IReferenceRateProvider referenceRates)
    {
        this.marketRates = marketRates;
        this.referenceRates = referenceRates;
    }

    public async Task<IReadOnlyList<CurrencyRateSnapshot>> GetRatesAsync(
        IEnumerable<int> currencyCodes,
        CancellationToken cancellationToken = default)
    {
        var requestedCodes = currencyCodes.Distinct().ToArray();
        var marketRatesTask = marketRates.GetRatesAsync(cancellationToken);
        var referenceRatesTask = referenceRates.GetRatesAsync(requestedCodes, cancellationToken);

        await Task.WhenAll(marketRatesTask, referenceRatesTask);

        var monoRates = marketRatesTask.Result;
        var nbuRates = referenceRatesTask.Result;
        var snapshots = new List<CurrencyRateSnapshot>(requestedCodes.Length);
        var now = DateTimeOffset.Now;

        foreach (var code in requestedCodes)
        {
            var monoRate = monoRates.FirstOrDefault(rate =>
                rate.CurrencyCodeA == code &&
                rate.CurrencyCodeB == HryvniaCode);

            nbuRates.TryGetValue(code, out var nbuRate);

            var currentRate = monoRate?.RateSell ?? monoRate?.RateBuy ?? nbuRate?.Rate ?? 0;
            var trend = nbuRate?.Trend ?? CurrencyTrend.Flat;
            snapshots.Add(new CurrencyRateSnapshot(code, currentRate, trend, now));
        }

        return snapshots;
    }
}
