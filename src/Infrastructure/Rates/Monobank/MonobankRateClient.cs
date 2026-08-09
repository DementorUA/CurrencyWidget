using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Rates;
using System.Net.Http.Json;

namespace CurrencyWidget.WinUI.Infrastructure.Rates.Monobank;

public sealed class MonobankRateClient : IMarketRateProvider
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    private static readonly Uri Endpoint = new("https://api.monobank.ua/bank/currency");

    public async Task<IReadOnlyList<BankExchangeRate>> GetRatesAsync(CancellationToken cancellationToken = default)
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                var rates = await Http.GetFromJsonAsync<MonobankRateDto[]>(Endpoint, cancellationToken)
                    ?? Array.Empty<MonobankRateDto>();

                return rates
                    .Select(rate => new BankExchangeRate(
                        rate.CurrencyCodeA,
                        rate.CurrencyCodeB,
                        rate.RateBuy,
                        rate.RateSell))
                    .ToArray();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                if (attempt == 2)
                    return Array.Empty<BankExchangeRate>();

                await Task.Delay(1000, cancellationToken);
            }
        }

        return Array.Empty<BankExchangeRate>();
    }
}
