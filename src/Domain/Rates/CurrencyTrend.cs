namespace CurrencyWidget.WinUI.Domain.Rates;

public sealed record CurrencyTrend(decimal Delta, decimal Percent)
{
    public static CurrencyTrend Flat { get; } = new(0, 0);

    public bool IsUp => Delta > 0;
    public bool IsDown => Delta < 0;
    public bool IsFlat => Delta == 0;

    public static CurrencyTrend From(decimal current, decimal? baseline)
    {
        if (current <= 0 || baseline is null or <= 0 || current == baseline.Value)
            return Flat;

        var delta = current - baseline.Value;
        return new CurrencyTrend(delta, delta / baseline.Value * 100);
    }
}
