using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
namespace WorldCup.Data.Services;

public static class BundledResourceFactory
{
    public static void EnsureAll()
    {
        PlayerImageFactory.EnsureDefaultPlaceholderFile();
        EnsurePitchImage();
    }
    public static string EnsurePitchImage()
    {
        var path = WorldCupPaths.Resolve(Path.Combine("Resources", "Images", "pitch.png"));
        if (File.Exists(path))
        {
            return path;
        }

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var bitmap = CreatePitchBitmap(960, 640);
        bitmap.Save(path, ImageFormat.Png);
        return path;
    }
    private static Bitmap CreatePitchBitmap(int width, int height)
    {
        var bitmap = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using (var grassBrush = new LinearGradientBrush(
                   new Rectangle(0, 0, width, height),
                   Color.FromArgb(58, 150, 88),
                   Color.FromArgb(38, 118, 68),
                   LinearGradientMode.Vertical))
        {
            graphics.FillRectangle(grassBrush, 0, 0, width, height);
        }

        var stripeWidth = width / 10f;
        using var stripeBrush = new SolidBrush(Color.FromArgb(24, 255, 255, 255));
        for (var stripe = 0; stripe < 10; stripe += 2)
        {
            graphics.FillRectangle(stripeBrush, stripe * stripeWidth, 0, stripeWidth, height);
        }

        using var linePen = new Pen(Color.FromArgb(230, 255, 255, 255), 3f);
        var margin = 28f;
        graphics.DrawRectangle(linePen, margin, margin, width - margin * 2, height - margin * 2);
        graphics.DrawLine(linePen, margin, height / 2f, width - margin, height / 2f);

        var centerX = width / 2f;
        var centerY = height / 2f;
        var circleRadius = height * 0.12f;
        graphics.DrawEllipse(linePen, centerX - circleRadius, centerY - circleRadius, circleRadius * 2, circleRadius * 2);
        graphics.FillEllipse(new SolidBrush(Color.FromArgb(230, 255, 255, 255)), centerX - 5, centerY - 5, 10, 10);

        var boxWidth = width * 0.18f;
        var boxHeight = height * 0.22f;
        graphics.DrawRectangle(linePen, centerX - boxWidth / 2, margin, boxWidth, boxHeight);
        graphics.DrawRectangle(
            linePen,
            centerX - boxWidth / 2,
            height - margin - boxHeight,
            boxWidth,
            boxHeight);

        return bitmap;
    }
}
