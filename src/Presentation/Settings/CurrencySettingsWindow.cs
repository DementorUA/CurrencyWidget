using CurrencyWidget.WinUI.Domain.Currencies;
using CurrencyWidget.WinUI.Platform.Windows;
using CurrencyWidget.WinUI.Presentation.Theme;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Media;

namespace CurrencyWidget.WinUI.Presentation.Settings;

public sealed class CurrencySettingsWindow : Window
{
    private readonly List<CurrencySelectionRowView> currencyRows = new();
    private readonly Button saveButton = new();
    private readonly TextBlock selectedCounter = new();
    private readonly Func<IReadOnlyList<int>, Task> saveSelection;
    private readonly Window owner;

    public CurrencySettingsWindow(
        Window owner,
        IReadOnlyList<CurrencyInfo> availableCurrencies,
        IEnumerable<int> selectedCurrencyCodes,
        Func<IReadOnlyList<int>, Task> saveSelection)
    {
        this.owner = owner;
        this.saveSelection = saveSelection;

        Title = "Валюты";
        ExtendsContentIntoTitleBar = true;
        Content = BuildContent(availableCurrencies, selectedCurrencyCodes.ToHashSet());

        ConfigureWindow();
        RefreshSaveButtonState();
    }

    private FrameworkElement BuildContent(IReadOnlyList<CurrencyInfo> currencies, HashSet<int> selectedCodes)
    {
        var root = new Border
        {
            Padding = new Thickness(20),
            CornerRadius = new CornerRadius(16),
            Background = WidgetTheme.Brush(WidgetTheme.SettingsBackground),
            Child = new Grid
            {
                RowSpacing = 14
            }
        };

        var grid = (Grid)root.Child;
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var title = new TextBlock
        {
            Text = "Валюты",
            FontFamily = new FontFamily("Segoe UI Variable Text"),
            FontSize = 23,
            FontWeight = new Windows.UI.Text.FontWeight { Weight = 700 },
            Foreground = WidgetTheme.Brush(Colors.White)
        };

        var subtitle = new TextBlock
        {
            Text = "Выбери валюты, которые будут отображаться в виджете",
            FontFamily = new FontFamily("Segoe UI Variable Text"),
            FontSize = 12,
            Foreground = WidgetTheme.Brush(WidgetTheme.SettingsMutedText),
            Margin = new Thickness(0, 3, 0, 0)
        };

        var header = new StackPanel();
        header.Children.Add(title);
        header.Children.Add(subtitle);

        var list = new StackPanel
        {
            Spacing = 7,
            Padding = new Thickness(0, 2, 8, 2)
        };

        foreach (var currency in currencies)
        {
            var row = new CurrencySelectionRowView(currency, selectedCodes.Contains(currency.Code), RefreshSaveButtonState);
            currencyRows.Add(row);
            list.Children.Add(row.Element);
        }

        var scroller = new ScrollViewer
        {
            Content = list,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };

        var actions = new Grid
        {
            ColumnSpacing = 12,
            Padding = new Thickness(0, 4, 0, 0)
        };
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        selectedCounter.FontFamily = new FontFamily("Segoe UI Variable Text");
        selectedCounter.FontSize = 12;
        selectedCounter.Foreground = WidgetTheme.Brush(WidgetTheme.SettingsMutedText);
        selectedCounter.VerticalAlignment = VerticalAlignment.Center;

        saveButton.Content = "Сохранить";
        saveButton.MinWidth = 112;
        saveButton.MinHeight = 36;
        saveButton.Click += SaveButton_Click;

        var cancelButton = new Button
        {
            Content = "Отмена",
            MinWidth = 96,
            MinHeight = 36
        };
        cancelButton.Click += (_, _) => Close();

        Grid.SetColumn(selectedCounter, 0);
        Grid.SetColumn(saveButton, 1);
        Grid.SetColumn(cancelButton, 2);
        actions.Children.Add(selectedCounter);
        actions.Children.Add(saveButton);
        actions.Children.Add(cancelButton);

        Grid.SetRow(header, 0);
        Grid.SetRow(scroller, 1);
        Grid.SetRow(actions, 2);
        grid.Children.Add(header);
        grid.Children.Add(scroller);
        grid.Children.Add(actions);

        return root;
    }

    private void ConfigureWindow()
    {
        var appWindow = WidgetWindowTools.GetAppWindow(this);
        WidgetWindowTools.PlaceNearOwner(
            this,
            owner,
            WidgetLayout.CurrencySettingsWindowWidth,
            WidgetLayout.CurrencySettingsWindowHeight,
            WidgetLayout.CurrencySettingsWindowGap);

        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
        }
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedCodes = currencyRows
            .Where(row => row.IsSelected)
            .Select(row => row.Code)
            .ToArray();

        if (selectedCodes.Length == 0)
            return;

        await saveSelection(selectedCodes);
        Close();
    }

    private void RefreshSaveButtonState()
    {
        var selectedCount = currencyRows.Count(row => row.IsSelected);
        selectedCounter.Text = $"Выбрано: {selectedCount}";
        saveButton.IsEnabled = selectedCount > 0;
    }
}
