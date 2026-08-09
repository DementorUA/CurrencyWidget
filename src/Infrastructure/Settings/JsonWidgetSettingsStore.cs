using CurrencyWidget.WinUI.Application.Abstractions;
using CurrencyWidget.WinUI.Domain.Settings;
using System.Text.Json;

namespace CurrencyWidget.WinUI.Infrastructure.Settings;

public sealed class JsonWidgetSettingsStore : IWidgetSettingsStore
{
    private const int MaxCorruptBackups = 5;

    private readonly string settingsPath;
    private readonly IWidgetLogger? logger;

    public JsonWidgetSettingsStore(string settingsPath, IWidgetLogger? logger = null)
    {
        this.settingsPath = settingsPath;
        this.logger = logger;
    }

    public WidgetSettings Load()
    {
        try
        {
            if (!File.Exists(settingsPath))
                return new WidgetSettings();

            var json = File.ReadAllText(settingsPath);
            var settings = JsonSerializer.Deserialize<WidgetSettings>(json) ?? new WidgetSettings();
            return WidgetSettingsNormalizer.Normalize(settings);
        }
        catch (Exception ex)
        {
            logger?.Error($"Failed to load settings from '{settingsPath}'. Restoring defaults.", ex);
            BackupCorruptSettings();
            return new WidgetSettings();
        }
    }

    public void Save(WidgetSettings settings)
    {
        try
        {
            var settingsDirectory = Path.GetDirectoryName(settingsPath)!;
            Directory.CreateDirectory(settingsDirectory);

            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            var tempPath = settingsPath + ".tmp";
            File.WriteAllText(tempPath, json);

            if (File.Exists(settingsPath))
            {
                File.Replace(tempPath, settingsPath, null);
            }
            else
            {
                File.Move(tempPath, settingsPath);
            }
        }
        catch (Exception ex)
        {
            logger?.Error($"Failed to save settings to '{settingsPath}'. Error type: {ex.GetType().FullName}", ex);
            throw;
        }
    }

    private void BackupCorruptSettings()
    {
        try
        {
            if (!File.Exists(settingsPath))
                return;

            var settingsDirectory = Path.GetDirectoryName(settingsPath)!;
            var backupPath = GetUniqueCorruptBackupPath(settingsDirectory);
            File.Move(settingsPath, backupPath);
            logger?.Info($"Corrupt settings moved to '{backupPath}'. Defaults restored.");
            PruneCorruptBackups(settingsDirectory);
        }
        catch (Exception ex)
        {
            logger?.Error($"Failed to backup corrupt settings from '{settingsPath}'.", ex);
        }
    }

    private static string GetUniqueCorruptBackupPath(string settingsDirectory)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var backupPath = Path.Combine(settingsDirectory, $"settings.corrupt.{timestamp}.json");

        for (var index = 1; File.Exists(backupPath); index++)
        {
            backupPath = Path.Combine(settingsDirectory, $"settings.corrupt.{timestamp}.{index}.json");
        }

        return backupPath;
    }

    private static void PruneCorruptBackups(string settingsDirectory)
    {
        var backups = Directory
            .EnumerateFiles(settingsDirectory, "settings.corrupt.*.json")
            .Select(path => new FileInfo(path))
            .OrderByDescending(file => file.LastWriteTimeUtc)
            .Skip(MaxCorruptBackups);

        foreach (var backup in backups)
        {
            backup.Delete();
        }
    }
}
