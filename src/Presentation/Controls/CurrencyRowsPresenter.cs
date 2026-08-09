using CurrencyWidget.WinUI.Domain.Currencies;
using CurrencyWidget.WinUI.Domain.Rates;
using Microsoft.UI.Xaml.Media;

namespace CurrencyWidget.WinUI.Presentation.Controls;

public sealed class CurrencyRowsPresenter
{
    private readonly StackPanel rowsPanel;
    private readonly Brush titleBrush;
    private readonly Brush mutedBrush;
    private readonly Brush upBrush;
    private readonly Brush downBrush;
    private readonly Brush dividerBrush;
    private readonly Dictionary<int, CurrencyRowView> rows = new();

    public CurrencyRowsPresenter(
        StackPanel rowsPanel,
        Brush titleBrush,
        Brush mutedBrush,
        Brush upBrush,
        Brush downBrush,
        Brush dividerBrush)
    {
        this.rowsPanel = rowsPanel;
        this.titleBrush = titleBrush;
        this.mutedBrush = mutedBrush;
        this.upBrush = upBrush;
        this.downBrush = downBrush;
        this.dividerBrush = dividerBrush;
    }

    public int Count => rows.Count;
    public IEnumerable<int> CurrencyCodes => rows.Keys;

    public void Build(IReadOnlyList<CurrencyInfo> currencies)
    {
        rowsPanel.Children.Clear();
        rows.Clear();

        for (var index = 0; index < currencies.Count; index++)
        {
            var currency = currencies[index];
            var row = new CurrencyRowView(
                currency,
                showDivider: index < currencies.Count - 1,
                titleBrush,
                mutedBrush,
                upBrush,
                downBrush,
                dividerBrush);

            rows[currency.Code] = row;
            rowsPanel.Children.Add(row.Element);
        }
    }

    public void Update(IEnumerable<CurrencyRateSnapshot> snapshots)
    {
        foreach (var snapshot in snapshots)
        {
            if (rows.TryGetValue(snapshot.CurrencyCode, out var row))
                row.Update(snapshot);
        }
    }
}
