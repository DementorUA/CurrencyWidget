using CurrencyWidget.WinUI.Application.Abstractions;

namespace CurrencyWidget.WinUI.Infrastructure.Logging;

public sealed class FileWidgetLogger : IWidgetLogger
{
    private readonly string logPath;

    public FileWidgetLogger(string logDirectory)
    {
        logPath = Path.Combine(logDirectory, "winui-crash.log");
    }

    public void Info(string message)
    {
        Write(message, null);
    }

    public void Error(string message, Exception exception)
    {
        Write(message, exception);
    }

    private void Write(string message, Exception? exception)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
            File.AppendAllText(
                logPath,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}{exception}{Environment.NewLine}");
        }
        catch
        {
            // Logging must never break the widget.
        }
    }
}
