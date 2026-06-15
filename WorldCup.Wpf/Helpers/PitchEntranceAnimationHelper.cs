using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
namespace WorldCup.Wpf.Helpers;

public static class PitchEntranceAnimationHelper
{
    private const double BaseVerticalOffset = 165;
    private const double VerticalVariance = 95;
    private const double HorizontalVariance = 105;
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(0.65);
    private static readonly TimeSpan Stagger = TimeSpan.FromMilliseconds(65);

    public static void Play(FrameworkElement element, bool enterFromTop, int orderIndex, int randomSeed)
    {
        var horizontalOffset = Jitter(randomSeed, HorizontalVariance);
        var verticalMagnitude = BaseVerticalOffset + Jitter(randomSeed + 17, VerticalVariance);
        var verticalOffset = enterFromTop ? -verticalMagnitude : verticalMagnitude;

        element.RenderTransformOrigin = new Point(0.5, 0.5);
        var transform = new TranslateTransform(horizontalOffset, verticalOffset);
        element.RenderTransform = transform;
        element.Opacity = 0;

        var beginTime = TimeSpan.FromMilliseconds(orderIndex * Stagger.TotalMilliseconds);
        var easing = new QuadraticEase { EasingMode = EasingMode.EaseOut };

        transform.BeginAnimation(
            TranslateTransform.XProperty,
            new DoubleAnimation(horizontalOffset, 0, Duration)
            {
                BeginTime = beginTime,
                EasingFunction = easing
            });
        transform.BeginAnimation(
            TranslateTransform.YProperty,
            new DoubleAnimation(verticalOffset, 0, Duration)
            {
                BeginTime = beginTime,
                EasingFunction = easing
            });
        element.BeginAnimation(
            UIElement.OpacityProperty,
            new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.45))
            {
                BeginTime = beginTime
            });
    }
    private static double Jitter(int seed, double range)
    {
        var normalized = Math.Abs(seed * 9301 + 49297) % 1000 / 1000.0;
        return normalized * range - range / 2;
    }
}
