using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Settings;
using CurrencyWidget.WinUI.Platform.Windows;
using CurrencyWidget.WinUI.Presentation.Views;
using Microsoft.UI.Xaml.Navigation;
using System.Threading;

namespace CurrencyWidget.WinUI;

public sealed partial class App : Microsoft.UI.Xaml.Application
{
    private static Mutex? singleInstanceMutex;
    private Window? window;

    public static AppServices Services { get; } = AppServices.Create();
    public static Window MainWindow { get; private set; } = null!;
    public static WidgetSettings Settings { get; private set; } = null!;

    public App()
    {
        singleInstanceMutex = new Mutex(true, "CurrencyWidgetWinUISingleInstance", out var created);
        if (!created)
            Environment.Exit(0);

        InitializeComponent();
        UnhandledException += OnUnhandledException;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs e)
    {
        try
        {
            Services.Logger.Info("Launch start");
            Settings = Services.SettingsStore.Load();
            Services.StartupManager.Apply(Settings.StartWithWindows);

            window ??= new Window();
            MainWindow = window;
            window.ExtendsContentIntoTitleBar = true;

            if (window.Content is not Frame rootFrame)
            {
                rootFrame = new Frame();
                rootFrame.NavigationFailed += OnNavigationFailed;
                window.Content = rootFrame;
            }

            rootFrame.Navigate(typeof(MainPage), e.Arguments);
            window.Activate();
            WidgetWindowTools.ConfigureAsWidget(window, Settings);
            Services.Appearance.Apply(window, Settings);
            Services.Logger.Info("Launch complete");
        }
        catch (Exception ex)
        {
            Services.Logger.Error("Launch failed", ex);
            throw;
        }
    }

    private static void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        Services.Logger.Error("Unhandled WinUI exception", e.Exception);
        e.Handled = false;
    }

    private static void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
    {
        throw new InvalidOperationException($"Failed to load page {e.SourcePageType.FullName}");
    }
}
