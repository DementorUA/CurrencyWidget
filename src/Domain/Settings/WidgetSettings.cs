namespace CurrencyWidget.WinUI.Domain.Settings;

public sealed class WidgetSettings
{
    public static readonly int[] DefaultCurrencyCodes = { 840, 978 };

    public int X { get; set; } = 80;
    public int Y { get; set; } = 60;
    public int Width { get; set; } = 360;
    public int Height { get; set; } = 246;
    public bool Locked { get; set; } = true;
    public bool StartWithWindows { get; set; } = true;
    public WidgetBackgroundMode BackgroundMode { get; set; } = WidgetBackgroundMode.Transparent;
    public List<int> Currencies { get; set; } = new(DefaultCurrencyCodes);
}
