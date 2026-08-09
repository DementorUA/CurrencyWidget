using CurrencyWidget.WinUI.Domain.Settings;
using CurrencyWidget.WinUI.Platform.Windows;
using CurrencyWidget.WinUI.Presentation.Controls;
using CurrencyWidget.WinUI.Presentation.Interaction;
using CurrencyWidget.WinUI.Presentation.Theme;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace CurrencyWidget.WinUI.Presentation.Views;

public sealed partial class MainPage : Page
{
    private readonly DispatcherTimer refreshTimer = new();
    private readonly SolidColorBrush titleBrush = WidgetTheme.Brush(WidgetTheme.TextPrimary);
    private readonly SolidColorBrush mutedBrush = WidgetTheme.Brush(WidgetTheme.TextSecondary);
    private readonly SolidColorBrush chromeHoverBrush = WidgetTheme.Brush(Color.FromArgb(255, 255, 255, 255));
    private readonly SolidColorBrush upBrush = WidgetTheme.Brush(WidgetTheme.TrendUp);
    private readonly SolidColorBrush downBrush = WidgetTheme.Brush(WidgetTheme.TrendDown);
    private readonly SolidColorBrush dividerBrush = WidgetTheme.Brush(WidgetTheme.Divider);
    private readonly AppServices services;
    private readonly WidgetSettings settings;
    private readonly Window mainWindow;

    private WidgetDragEngine? dragEngine;
    private CurrencyRowsPresenter rowsPresenter = null!;
    private CancellationTokenSource refreshCancellation = new();
    private bool isUpdatingRates;

    public MainPage()
    {
        services = App.Services;
        settings = App.Settings;
        mainWindow = App.MainWindow;

        InitializeComponent();

        rowsPresenter = new CurrencyRowsPresenter(
            RowsPanel,
            titleBrush,
            mutedBrush,
            upBrush,
            downBrush,
            dividerBrush);

        BuildRows();
        ApplyBackgroundMode();

        refreshTimer.Interval = TimeSpan.FromMinutes(5);
        refreshTimer.Tick += RefreshTimer_Tick;

        Loaded += MainPage_Loaded;
        Unloaded += MainPage_Unloaded;
    }

    private void BuildRows()
    {
        var currencies = services.Currencies.GetVisibleCurrencies(settings);
        rowsPresenter.Build(currencies);
    }

    private async void MainPage_Loaded(object sender, RoutedEventArgs e)
    {
        dragEngine ??= new WidgetDragEngine(Root, mainWindow, settings, SaveWindowBounds);
        ResizeToContent();
        await UpdateRatesAsync(refreshCancellation.Token);
        refreshTimer.Start();
    }

    private void MainPage_Unloaded(object sender, RoutedEventArgs e)
    {
        refreshTimer.Stop();
        refreshCancellation.Cancel();
        refreshCancellation.Dispose();
        refreshCancellation = new CancellationTokenSource();
        isUpdatingRates = false;
    }

    private async void RefreshTimer_Tick(object? sender, object e)
    {
        await UpdateRatesAsync(refreshCancellation.Token);
    }

    private async Task UpdateRatesAsync(CancellationToken cancellationToken = default)
    {
        if (isUpdatingRates)
            return;

        isUpdatingRates = true;
        StatusText.Text = "Обновление...";

        try
        {
            var snapshots = await services.ExchangeRates.GetRatesAsync(rowsPresenter.CurrencyCodes, cancellationToken);
            rowsPresenter.Update(snapshots);

            StatusText.Text = $"Обновлено: {DateTime.Now:HH:mm}";
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            services.Logger.Error("Rates update failed", ex);
            StatusText.Text = "Ошибка обновления";
        }
        finally
        {
            isUpdatingRates = false;
        }
    }

    private void Root_PointerPressed(object sender, PointerRoutedEventArgs e)
    {
        dragEngine?.OnPointerPressed(e);
    }

    private void Root_PointerMoved(object sender, PointerRoutedEventArgs e)
    {
        dragEngine?.OnPointerMoved(e);
    }

    private void Root_PointerReleased(object sender, PointerRoutedEventArgs e)
    {
        dragEngine?.OnPointerReleased(e);
    }

    private void Root_PointerCanceled(object sender, PointerRoutedEventArgs e)
    {
        dragEngine?.OnPointerCanceled(e);
    }

    private void Root_PointerCaptureLost(object sender, PointerRoutedEventArgs e)
    {
        dragEngine?.OnPointerCaptureLost(e);
    }

    private void WidgetMenu_Opening(object sender, object e)
    {
        StartupItem.IsChecked = settings.StartWithWindows;
        TransparentBackgroundItem.IsChecked = settings.BackgroundMode == WidgetBackgroundMode.Transparent;
        AcrylicBackgroundItem.IsChecked = settings.BackgroundMode == WidgetBackgroundMode.Acrylic;
        DarkBackgroundItem.IsChecked = settings.BackgroundMode == WidgetBackgroundMode.Dark;
        UpdatePinVisual();
    }

    private void MoreButton_Click(object sender, RoutedEventArgs e)
    {
        if (Resources["WidgetMenu"] is MenuFlyout menu)
            menu.ShowAt((FrameworkElement)sender);
    }

    private void LockItem_Click(object sender, RoutedEventArgs e)
    {
        settings.Locked = !settings.Locked;
        SaveWindowBounds();
        ApplyLockedVisualState();
        UpdatePinVisual();
    }

    private async void RefreshItem_Click(object sender, RoutedEventArgs e)
    {
        await UpdateRatesAsync(refreshCancellation.Token);
    }

    private void ChromeButton_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        if (sender is Button { Content: FontIcon icon })
            icon.Foreground = chromeHoverBrush;
    }

    private void ChromeButton_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        MoreIcon.Foreground = mutedBrush;
        RefreshIcon.Foreground = mutedBrush;
        UpdatePinVisual();
    }

    private void CurrenciesItem_Click(object sender, RoutedEventArgs e)
    {
        services.CurrencySettingsWindow.Show(mainWindow, settings, async () =>
        {
            BuildRows();
            ResizeToContent();
            await UpdateRatesAsync(refreshCancellation.Token);
        });
    }

    private void StartupItem_Click(object sender, RoutedEventArgs e)
    {
        settings.StartWithWindows = StartupItem.IsChecked;
        services.SettingsStore.Save(settings);
        services.StartupManager.Apply(settings.StartWithWindows);
    }

    private void TransparentBackgroundItem_Click(object sender, RoutedEventArgs e)
    {
        SetBackgroundMode(WidgetBackgroundMode.Transparent);
    }

    private void AcrylicBackgroundItem_Click(object sender, RoutedEventArgs e)
    {
        SetBackgroundMode(WidgetBackgroundMode.Acrylic);
    }

    private void DarkBackgroundItem_Click(object sender, RoutedEventArgs e)
    {
        SetBackgroundMode(WidgetBackgroundMode.Dark);
    }

    private void ExitItem_Click(object sender, RoutedEventArgs e)
    {
        App.Current.Exit();
    }

    private void SetBackgroundMode(WidgetBackgroundMode mode)
    {
        settings.BackgroundMode = mode;
        services.SettingsStore.Save(settings);
        ApplyBackgroundMode();
    }

    private void ApplyBackgroundMode()
    {
        services.Appearance.Apply(mainWindow, settings);
        Background = services.Appearance.CreateWindowBrush(settings);
        Root.Background = services.Appearance.CreateWindowBrush(settings);
        Surface.Background = services.Appearance.CreateSurfaceBrush(settings);

        ApplyLockedVisualState();
        UpdatePinVisual();
    }

    private void ApplyLockedVisualState()
    {
        Surface.BorderThickness = new Thickness(0);
        Surface.BorderBrush = WidgetTheme.Brush(WidgetTheme.Transparent);
    }

    private void UpdatePinVisual()
    {
        PinIcon.Foreground = settings.Locked
            ? WidgetTheme.Brush(WidgetTheme.TextSecondary)
            : WidgetTheme.Brush(Color.FromArgb(255, 96, 165, 250));
    }

    private void ResizeToContent()
    {
        var height = WidgetLayout.WidgetBaseHeight + rowsPresenter.Count * WidgetLayout.CurrencyRowHeight;

        WidgetWindowTools.Resize(mainWindow, WidgetLayout.WidgetWidth, height);
        settings.Width = WidgetLayout.WidgetWidth;
        settings.Height = height;
        services.SettingsStore.Save(settings);
    }

    private void SaveWindowBounds()
    {
        WidgetWindowTools.CaptureBounds(mainWindow, settings);
        services.SettingsStore.Save(settings);
    }
}
