namespace CurrencyWidget.WinUI.Application.Abstractions;

public interface IWidgetLogger
{
    void Info(string message);
    void Error(string message, Exception exception);
}
