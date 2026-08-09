using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace CurrencyWidget.WinUI.Presentation.Theme;

public static class WidgetTheme
{
    public static readonly Color TextPrimary = Color.FromArgb(255, 236, 242, 249);
    public static readonly Color TextSecondary = Color.FromArgb(190, 174, 184, 199);
    public static readonly Color TextSecondaryStrong = Color.FromArgb(210, 229, 235, 244);
    public static readonly Color TrendUp = Color.FromArgb(255, 68, 207, 124);
    public static readonly Color TrendDown = Color.FromArgb(255, 255, 82, 99);
    public static readonly Color Divider = Color.FromArgb(30, 255, 255, 255);
    public static readonly Color Transparent = Colors.Transparent;

    public static readonly Color SettingsBackground = Color.FromArgb(248, 18, 24, 33);
    public static readonly Color SettingsMutedText = Color.FromArgb(180, 174, 184, 199);
    public static readonly Color SettingsRowBorder = Color.FromArgb(28, 255, 255, 255);
    public static readonly Color SettingsRowSelected = Color.FromArgb(78, 56, 189, 248);
    public static readonly Color SettingsRowIdle = Color.FromArgb(34, 255, 255, 255);

    public static SolidColorBrush Brush(Color color) => new(color);
}
