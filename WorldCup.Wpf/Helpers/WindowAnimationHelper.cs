using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
namespace WorldCup.Wpf.Helpers;

public static class WindowAnimationHelper
{
    public static void PlayTeamOpenAnimation(Window window)
    {
        var duration = TimeSpan.FromSeconds(0.5);
        window.Opacity = 0;
        window.BeginAnimation(Window.OpacityProperty, new DoubleAnimation(0, 1, duration));

        if (window.Content is not FrameworkElement root)
        {
            return;
        }

        root.RenderTransformOrigin = new Point(0.5, 0.5);
        var transform = new ScaleTransform(0.92, 0.92);
        root.RenderTransform = transform;
        transform.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.92, 1, duration));
        transform.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.92, 1, duration));
    }
    public static void PlayPlayerOpenAnimation(Window window)
    {
        var duration = TimeSpan.FromSeconds(0.3);
        window.Opacity = 0;
        window.BeginAnimation(Window.OpacityProperty, new DoubleAnimation(0, 1, duration));

        if (window.Content is not FrameworkElement root)
        {
            return;
        }

        root.RenderTransformOrigin = new Point(0.5, 0.5);
        var transform = new TranslateTransform(0, 36);
        root.RenderTransform = transform;
        var easing = new QuadraticEase { EasingMode = EasingMode.EaseOut };
        transform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(36, 0, duration) { EasingFunction = easing });
    }
}
