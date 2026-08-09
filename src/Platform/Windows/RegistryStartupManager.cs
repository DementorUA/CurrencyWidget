using CurrencyWidget.WinUI.Application.Abstractions;
using Microsoft.Win32;

namespace CurrencyWidget.WinUI.Platform.Windows;

public sealed class RegistryStartupManager : IStartupManager
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "CurrencyWidget.WinUI";

    public void Apply(bool enabled)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
        if (key == null)
            return;

        if (!enabled)
        {
            key.DeleteValue(ValueName, false);
            return;
        }

        var exePath = Environment.ProcessPath;
        if (!string.IsNullOrWhiteSpace(exePath))
            key.SetValue(ValueName, $"\"{exePath}\"");
    }
}
