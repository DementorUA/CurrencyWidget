using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Settings;
using CurrencyWidget.WinUI.Infrastructure.Settings;
using System.Text.Json;

namespace CurrencyWidget.Tests;

public sealed class JsonWidgetSettingsStoreTests
{
    [Fact]
    public void Load_ReturnsDefaultSettings_WhenSettingsFileDoesNotExist()
    {
        using var directory = new TempSettingsDirectory();
        var store = new JsonWidgetSettingsStore(directory.SettingsPath);

        var settings = store.Load();

        Assert.Equal(WidgetSettings.DefaultCurrencyCodes, settings.Currencies);
        Assert.Equal(80, settings.X);
        Assert.Equal(60, settings.Y);
    }

    [Fact]
    public void Load_MovesCorruptSettingsToBackupAndReturnsDefaults()
    {
        using var directory = new TempSettingsDirectory();
        var logger = new TestWidgetLogger();
        File.WriteAllText(directory.SettingsPath, "{ broken json");
        var store = new JsonWidgetSettingsStore(directory.SettingsPath, logger);

        var settings = store.Load();

        Assert.Equal(WidgetSettings.DefaultCurrencyCodes, settings.Currencies);
        Assert.False(File.Exists(directory.SettingsPath));
        var backup = Assert.Single(Directory.GetFiles(directory.Path, "settings.corrupt.*.json"));
        Assert.Equal("{ broken json", File.ReadAllText(backup));
        Assert.Contains(logger.Infos, message => message.Contains("Defaults restored", StringComparison.Ordinal));
        Assert.Contains(logger.Errors, entry => entry.Message.Contains("Failed to load settings", StringComparison.Ordinal));
    }

    [Fact]
    public void Load_KeepsOnlyKnownDistinctCurrencies()
    {
        using var directory = new TempSettingsDirectory();
        File.WriteAllText(directory.SettingsPath, """
            {
              "Currencies": [840, 999, 840, 978]
            }
            """);
        var store = new JsonWidgetSettingsStore(directory.SettingsPath);

        var settings = store.Load();

        Assert.Equal(new[] { 840, 978 }, settings.Currencies);
    }

    [Theory]
    [InlineData("""{ "Currencies": [] }""")]
    [InlineData("""{ "Currencies": [999, 1000] }""")]
    [InlineData("""{ "Currencies": null }""")]
    public void Load_UsesDefaultCurrencies_WhenCurrencyListIsEmptyOrInvalid(string json)
    {
        using var directory = new TempSettingsDirectory();
        File.WriteAllText(directory.SettingsPath, json);
        var store = new JsonWidgetSettingsStore(directory.SettingsPath);

        var settings = store.Load();

        Assert.Equal(WidgetSettings.DefaultCurrencyCodes, settings.Currencies);
    }

    [Fact]
    public void Save_WritesValidJsonAndLeavesNoTemporaryFile()
    {
        using var directory = new TempSettingsDirectory();
        var store = new JsonWidgetSettingsStore(directory.SettingsPath);
        var settings = new WidgetSettings
        {
            X = 120,
            Y = 140,
            Width = 400,
            Height = 300,
            Currencies = new List<int> { 840, 978, 826 }
        };

        store.Save(settings);

        Assert.True(File.Exists(directory.SettingsPath));
        Assert.False(File.Exists(directory.SettingsPath + ".tmp"));
        var reloaded = JsonSerializer.Deserialize<WidgetSettings>(File.ReadAllText(directory.SettingsPath));
        Assert.NotNull(reloaded);
        Assert.Equal(settings.X, reloaded.X);
        Assert.Equal(settings.Currencies, reloaded.Currencies);
    }

    [Fact]
    public void Load_KeepsOnlyFiveLatestCorruptBackups()
    {
        using var directory = new TempSettingsDirectory();
        var store = new JsonWidgetSettingsStore(directory.SettingsPath);

        for (var index = 0; index < 7; index++)
        {
            File.WriteAllText(directory.SettingsPath, "{ broken json");
            _ = store.Load();
            Thread.Sleep(1100);
        }

        Assert.Equal(5, Directory.GetFiles(directory.Path, "settings.corrupt.*.json").Length);
    }

    private sealed class TempSettingsDirectory : IDisposable
    {
        public TempSettingsDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "CurrencyWidget.Tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
            SettingsPath = System.IO.Path.Combine(Path, "settings.json");
        }

        public string Path { get; }
        public string SettingsPath { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }

    private sealed class TestWidgetLogger : IWidgetLogger
    {
        public List<string> Infos { get; } = new();
        public List<(string Message, Exception Exception)> Errors { get; } = new();

        public void Info(string message)
        {
            Infos.Add(message);
        }

        public void Error(string message, Exception exception)
        {
            Errors.Add((message, exception));
        }
    }
}
