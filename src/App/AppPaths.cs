namespace CurrencyWidget.WinUI;

public static class AppPaths
{
    public static string AppDataDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "CurrencyWidget");

    public static string SettingsFile { get; } = Path.Combine(AppDataDirectory, "settings.json");
}
