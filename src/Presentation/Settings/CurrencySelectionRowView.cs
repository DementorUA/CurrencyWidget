using CurrencyWidget.WinUI.Domain.Currencies;
using CurrencyWidget.WinUI.Presentation.Controls;
using CurrencyWidget.WinUI.Presentation.Theme;
using Microsoft.UI;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace CurrencyWidget.WinUI.Presentation.Settings;

public sealed class CurrencySelectionRowView
{
    private readonly Border container;
    private readonly CheckBox checkBox;

    public CurrencySelectionRowView(CurrencyInfo currency, bool isSelected, Action selectionChanged)
    {
        Code = currency.Code;

        checkBox = new CheckBox
        {
            Tag = currency.Code,
            IsChecked = isSelected,
            MinWidth = 24,
            VerticalAlignment = VerticalAlignment.Center
        };

        container = new Border
        {
            MinHeight = 48,
            Padding = new Thickness(10, 7, 12, 7),
            CornerRadius = new CornerRadius(10),
            BorderBrush = WidgetTheme.Brush(WidgetTheme.SettingsRowBorder),
            BorderThickness = new Thickness(1),
            Background = CreateRowBrush(isSelected),
            Child = BuildContent(currency)
        };

        container.Tapped += (_, e) => Toggle(e);
        checkBox.Tapped += (_, e) => e.Handled = true;
        checkBox.Checked += (_, _) => UpdateSelectionState(selectionChanged);
        checkBox.Unchecked += (_, _) => UpdateSelectionState(selectionChanged);
    }

    public int Code { get; }
    public Border Element => container;
    public bool IsSelected => checkBox.IsChecked == true;

    private Grid BuildContent(CurrencyInfo currency)
    {
        var rowGrid = new Grid
        {
            ColumnSpacing = 10
        };
        rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
        rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(54) });
        rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var flag = CurrencyFlagIconFactory.Create(currency, 30);
        var codeText = CreateText(currency.Alpha, 15, 700, Colors.White);
        var nameText = CreateText(currency.Name, 13, 500, WidgetTheme.TextSecondaryStrong);
        nameText.TextTrimming = TextTrimming.CharacterEllipsis;

        Grid.SetColumn(checkBox, 0);
        Grid.SetColumn(flag, 1);
        Grid.SetColumn(codeText, 2);
        Grid.SetColumn(nameText, 3);

        rowGrid.Children.Add(checkBox);
        rowGrid.Children.Add(flag);
        rowGrid.Children.Add(codeText);
        rowGrid.Children.Add(nameText);

        return rowGrid;
    }

    private void Toggle(TappedRoutedEventArgs e)
    {
        checkBox.IsChecked = checkBox.IsChecked != true;
        e.Handled = true;
    }

    private void UpdateSelectionState(Action selectionChanged)
    {
        container.Background = CreateRowBrush(IsSelected);
        selectionChanged();
    }

    private static TextBlock CreateText(string text, double size, ushort weight, Color color)
    {
        return new TextBlock
        {
            Text = text,
            FontFamily = new FontFamily("Segoe UI Variable Text"),
            FontSize = size,
            FontWeight = new Windows.UI.Text.FontWeight { Weight = weight },
            Foreground = WidgetTheme.Brush(color),
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    private static Brush CreateRowBrush(bool isSelected)
    {
        return WidgetTheme.Brush(isSelected
            ? WidgetTheme.SettingsRowSelected
            : WidgetTheme.SettingsRowIdle);
    }
}
