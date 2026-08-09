using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Application.Currencies;
using CurrencyWidget.WinUI.Application.Rates;
using CurrencyWidget.WinUI.Infrastructure.Logging;
using CurrencyWidget.WinUI.Infrastructure.Rates.Monobank;
using CurrencyWidget.WinUI.Infrastructure.Rates.NationalBank;
using CurrencyWidget.WinUI.Infrastructure.Settings;
using CurrencyWidget.WinUI.Platform.Windows;
using CurrencyWidget.WinUI.Presentation.Appearance;
using CurrencyWidget.WinUI.Presentation.Settings;

namespace CurrencyWidget.WinUI;

public sealed class AppServices
{
    private AppServices(
        IWidgetSettingsStore settingsStore,
        IStartupManager startupManager,
        IWidgetLogger logger,
        IExchangeRateService exchangeRates,
        ICurrencySelectionService currencies,
        IWidgetAppearanceService appearance,
        ICurrencySettingsWindowService currencySettingsWindow)
    {
        SettingsStore = settingsStore;
        StartupManager = startupManager;
        Logger = logger;
        ExchangeRates = exchangeRates;
        Currencies = currencies;
        Appearance = appearance;
        CurrencySettingsWindow = currencySettingsWindow;
    }

    public IWidgetSettingsStore SettingsStore { get; }
    public IStartupManager StartupManager { get; }
    public IWidgetLogger Logger { get; }
    public IExchangeRateService ExchangeRates { get; }
    public ICurrencySelectionService Currencies { get; }
    public IWidgetAppearanceService Appearance { get; }
    public ICurrencySettingsWindowService CurrencySettingsWindow { get; }

    public static AppServices Create()
    {
        var logger = new FileWidgetLogger(AppPaths.AppDataDirectory);
        var settingsStore = new JsonWidgetSettingsStore(AppPaths.SettingsFile, logger);
        var currencies = new CurrencySelectionService();
        var monobank = new MonobankRateClient();
        var nationalBank = new NationalBankRateClient();

        return new AppServices(
            settingsStore,
            new RegistryStartupManager(),
            logger,
            new ExchangeRateService(monobank, nationalBank),
            currencies,
            new WidgetAppearanceService(logger),
            new CurrencySettingsWindowService(currencies, settingsStore));
    }
}
