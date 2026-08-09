using CurrencyWidget.WinUI.Domain.Currencies;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace CurrencyWidget.WinUI.Presentation.Controls;

public static class CurrencyFlagIconFactory
{
    public static Image Create(CurrencyInfo currency, double size)
    {
        return new Image
        {
            Width = size,
            Height = size,
            Source = new SvgImageSource(new Uri($"ms-appx:///Assets/Flags/{currency.Alpha.ToLowerInvariant()}.svg")),
            Stretch = Stretch.UniformToFill,
            VerticalAlignment = VerticalAlignment.Center
        };
    }
}
