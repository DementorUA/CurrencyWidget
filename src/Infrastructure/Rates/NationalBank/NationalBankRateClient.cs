using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Currencies;
using CurrencyWidget.WinUI.Domain.Rates;
using System.Globalization;
using System.Net.Http.Json;

namespace CurrencyWidget.WinUI.Infrastructure.Rates.NationalBank;

public sealed class NationalBankRateClient : IReferenceRateProvider
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    private static readonly Uri Endpoint = new("https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?json");
    private static readonly Uri HistoryEndpoint = new("https://bank.gov.ua/NBU_Exchange/exchange_site");

    public async Task<IReadOnlyDictionary<int, ReferenceExchangeRate>> GetRatesAsync(
        IEnumerable<int> currencyCodes,
        CancellationToken cancellationToken = default)
    {
        var requestedCodes = currencyCodes
            .Distinct()
            .Where(CurrencyCatalog.Known.ContainsKey)
            .ToArray();

        var historyTasks = requestedCodes
            .Select(code => GetHistoryRateAsync(code, cancellationToken))
            .ToArray();

        var historyRates = await Task.WhenAll(historyTasks);
        var rates = historyRates
            .Where(rate => rate is not null)
            .ToDictionary(rate => rate!.CurrencyCode, rate => rate!);

        if (rates.Count == requestedCodes.Length)
            return rates;

        foreach (var rate in await GetCurrentRatesAsync(requestedCodes, cancellationToken))
            rates.TryAdd(rate.Key, rate.Value);

        return rates;
    }

    private static async Task<IReadOnlyDictionary<int, ReferenceExchangeRate>> GetCurrentRatesAsync(
        IReadOnlyCollection<int> requestedCodes,
        CancellationToken cancellationToken)
    {
        if (requestedCodes.Count == 0)
            return new Dictionary<int, ReferenceExchangeRate>();

        for (var attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                var currentRates = await Http.GetFromJsonAsync<NationalBankRateDto[]>(Endpoint, cancellationToken)
                    ?? Array.Empty<NationalBankRateDto>();

                return currentRates
                    .Where(rate => requestedCodes.Contains(rate.R030))
                    .ToDictionary(
                        rate => rate.R030,
                        rate => new ReferenceExchangeRate(rate.R030, rate.Rate, null, DateTimeOffset.Now));
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                if (attempt == 1)
                    break;

                await Task.Delay(800, cancellationToken);
            }
        }

        return new Dictionary<int, ReferenceExchangeRate>();
    }

    private static async Task<ReferenceExchangeRate?> GetHistoryRateAsync(
        int currencyCode,
        CancellationToken cancellationToken)
    {
        var currency = CurrencyCatalog.Known[currencyCode];
        var end = DateTime.Today.AddDays(1);
        var start = end.AddDays(-14);
        var uri = new Uri(
            $"{HistoryEndpoint}?start={start:yyyyMMdd}&end={end:yyyyMMdd}&valcode={currency.Alpha.ToLowerInvariant()}&sort=exchangedate&order=desc&json");

        for (var attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                var history = await Http.GetFromJsonAsync<NationalBankHistoryRateDto[]>(uri, cancellationToken)
                    ?? Array.Empty<NationalBankHistoryRateDto>();

                var rates = history
                    .Where(rate => rate.R030 == currencyCode && rate.Rate > 0)
                    .OrderByDescending(rate => ParseExchangeDate(rate.ExchangeDate))
                    .ToArray();

                if (rates.Length == 0)
                    return null;

                var current = rates[0];
                var previous = rates
                    .Skip(1)
                    .FirstOrDefault(rate => ParseExchangeDate(rate.ExchangeDate) < ParseExchangeDate(current.ExchangeDate));

                return new ReferenceExchangeRate(
                    currencyCode,
                    current.Rate,
                    previous?.Rate,
                    DateTimeOffset.Now);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                if (attempt == 1)
                    break;

                await Task.Delay(800, cancellationToken);
            }
        }

        return null;
    }

    private static DateOnly ParseExchangeDate(string? value)
    {
        return DateOnly.TryParseExact(
            value,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date)
            ? date
            : DateOnly.MinValue;
    }
}
