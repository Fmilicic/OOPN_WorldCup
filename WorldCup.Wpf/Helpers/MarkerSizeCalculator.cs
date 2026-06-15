using System.Globalization;
using System.Windows;
using System.Windows.Media;
namespace WorldCup.Wpf.Helpers;

public static class MarkerSizeCalculator
{
    public const double StandardWidth = 90;
    private const double ImageSize = 40;
    private const double NumberHeight = 16;
    private const double VerticalPadding = 14;

    public static double MeasureHeight(string name, double scale)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ScaledBaseHeight(scale) + 12 * scale;
        }

        var contentWidth = ScaledContentWidth(scale);
        var fontSize = ScaledNameFontSize(scale);
        var textHeight = MeasureWrappedTextHeight(name, fontSize, contentWidth);

        if (textHeight > 48 * scale)
        {
            fontSize = Math.Max(7, 8 * scale);
            textHeight = MeasureWrappedTextHeight(name, fontSize, contentWidth);
        }

        return ScaledBaseHeight(scale) + textHeight + 8 * scale;
    }
    public static double ScaledWidth(double scale) => StandardWidth * scale;

    public static double ScaledContentWidth(double scale) => 78 * scale;

    public static double ScaledImageSize(double scale) => ImageSize * scale;

    public static double ScaledNameFontSize(double scale) => Math.Max(7, 9 * scale);

    private static double ScaledBaseHeight(double scale) =>
        ScaledImageSize(scale) + NumberHeight * scale + VerticalPadding * scale;

    private static double MeasureWrappedTextHeight(string text, double fontSize, double maxWidth)
    {
        var pixelsPerDip = 1.0;
        if (Application.Current?.MainWindow is not null)
        {
            pixelsPerDip = VisualTreeHelper.GetDpi(Application.Current.MainWindow).PixelsPerDip;
        }

        var formatted = new FormattedText(
            text,
            CultureInfo.CurrentUICulture,
            FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
            fontSize,
            Brushes.Black,
            pixelsPerDip)
        {
            MaxTextWidth = maxWidth
        };

        return Math.Ceiling(formatted.Height);
    }
}
