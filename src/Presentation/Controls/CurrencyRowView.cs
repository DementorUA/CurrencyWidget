using CurrencyWidget.WinUI.Domain.Currencies;
using CurrencyWidget.WinUI.Domain.Rates;
using CurrencyWidget.WinUI.Presentation.Theme;
using Microsoft.UI.Xaml.Media;
using Windows.UI.Text;

namespace CurrencyWidget.WinUI.Presentation.Controls;

public sealed class CurrencyRowView
{
    private readonly TextBlock rateText;
    private readonly TextBlock percentText;
    private readonly TextBlock amountText;
    private readonly Brush mutedBrush;
    private readonly Brush upBrush;
    private readonly Brush downBrush;

    public CurrencyRowView(
        CurrencyInfo currency,
        bool showDivider,
        Brush titleBrush,
        Brush mutedBrush,
        Brush upBrush,
        Brush downBrush,
        Brush dividerBrush)
    {
        this.mutedBrush = mutedBrush;
        this.upBrush = upBrush;
        this.downBrush = downBrush;

        var container = new Grid
        {
            Height = 65,
            RowSpacing = 0
        };

        container.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        container.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var rowGrid = new Grid
        {
            ColumnSpacing = 10,
            VerticalAlignment = VerticalAlignment.Center
        };

        rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
        rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(64) });
        rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });

        AddToGrid(rowGrid, CurrencyFlagIconFactory.Create(currency, 30), 0);
        AddToGrid(rowGrid, CreateText(currency.Alpha, 20, 600, titleBrush), 1);

        var ratePanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 7,
            VerticalAlignment = VerticalAlignment.Center
        };

        rateText = CreateText("--.--", 26, 400, titleBrush);
        rateText.FontFamily = new FontFamily("Segoe UI Variable Display");

        var unitText = CreateText("UAH", 12, 600, mutedBrush);
        unitText.Margin = new Thickness(0, 8, 0, 0);

        ratePanel.Children.Add(rateText);
        ratePanel.Children.Add(unitText);
        AddToGrid(rowGrid, ratePanel, 2);

        var trendPanel = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 2
        };

        percentText = CreateText("\u25AC 0.00%", 13, 700, mutedBrush);
        percentText.HorizontalAlignment = HorizontalAlignment.Right;

        amountText = CreateText("0.00", 15, 500, mutedBrush);
        amountText.HorizontalAlignment = HorizontalAlignment.Right;

        trendPanel.Children.Add(percentText);
        trendPanel.Children.Add(amountText);
        AddToGrid(rowGrid, trendPanel, 3);

        container.Children.Add(rowGrid);

        if (showDivider)
        {
            var divider = new Border
            {
                Height = 1,
                Background = dividerBrush,
                VerticalAlignment = VerticalAlignment.Bottom
            };
            Grid.SetRow(divider, 1);
            container.Children.Add(divider);
        }

        Element = container;
    }

    public FrameworkElement Element { get; }

    public void Update(CurrencyRateSnapshot snapshot)
    {
        rateText.Text = snapshot.Rate > 0 ? snapshot.Rate.ToString("0.00") : "--.--";

        var trend = snapshot.Trend;
        if (trend.IsFlat)
        {
            percentText.Text = "\u25AC 0.00%";
            amountText.Text = "0.00";
            percentText.Foreground = mutedBrush;
            amountText.Foreground = mutedBrush;
            return;
        }

        var brush = trend.IsUp ? upBrush : downBrush;
        var marker = trend.IsUp ? "\u25B2" : "\u25BC";

        percentText.Text = $"{marker} {Math.Abs(trend.Percent):0.00}%";
        amountText.Text = $"{trend.Delta:+0.00;-0.00}";
        percentText.Foreground = brush;
        amountText.Foreground = brush;
    }

    private static void AddToGrid(Grid grid, FrameworkElement element, int column)
    {
        Grid.SetColumn(element, column);
        grid.Children.Add(element);
    }

    private static TextBlock CreateText(string text, double size, ushort weight, Brush brush)
    {
        return new TextBlock
        {
            Text = text,
            FontFamily = new FontFamily("Segoe UI Variable Text"),
            FontSize = size,
            FontWeight = new FontWeight { Weight = weight },
            Foreground = brush,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
    }
}
