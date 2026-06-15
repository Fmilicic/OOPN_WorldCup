using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
namespace WorldCup.Data.Services;

public static class PlayerImageFactory
{
    public const int ImageSize = 64;

    public static bool ImageExists(string fifaCode, int shirtNumber) =>
        File.Exists(PlayerImageResolver.GetPlayerImageFilePath(fifaCode, shirtNumber));

    public static string EnsureDefaultPlaceholderFile()
    {
        var path = PlayerImageResolver.GetDefaultImagePath();
        if (File.Exists(path))
        {
            return path;
        }

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var bitmap = CreateDefaultPlaceholder();
        bitmap.Save(path, ImageFormat.Png);
        return path;
    }
    public static string EnsurePlayerPlaceholderFile(string fifaCode, int shirtNumber, string playerName)
    {
        var path = PlayerImageResolver.GetPlaceholderFilePath(fifaCode, shirtNumber);
        if (File.Exists(path))
        {
            return path;
        }

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var bitmap = CreatePlayerPlaceholder(fifaCode, shirtNumber, playerName);
        bitmap.Save(path, ImageFormat.Png);
        return path;
    }
    public static Bitmap CreateDefaultPlaceholder()
    {
        var bitmap = new Bitmap(ImageSize, ImageSize);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.FromArgb(220, 225, 230));
        using var brush = new SolidBrush(Color.FromArgb(130, 140, 155));
        graphics.FillEllipse(brush, 22, 10, 20, 20);
        graphics.FillEllipse(brush, 16, 32, 32, 26);
        return bitmap;
    }
    public static Bitmap CreatePlayerPlaceholder(string fifaCode, int shirtNumber, string playerName)
    {
        var bitmap = new Bitmap(ImageSize, ImageSize);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        var teamColor = GetTeamColor(fifaCode);
        using (var background = new LinearGradientBrush(new Point(0, 0), new Point(0, ImageSize), teamColor, Darken(teamColor, 0.2f)))
        {
            graphics.FillRectangle(background, 0, 0, ImageSize, ImageSize);
        }

        using var textBrush = new SolidBrush(Color.White);
        using var numberFont = new Font("Segoe UI", 16, FontStyle.Bold, GraphicsUnit.Pixel);
        using var initialsFont = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Pixel);

        var numberText = shirtNumber.ToString();
        var numberSize = graphics.MeasureString(numberText, numberFont);
        graphics.DrawString(numberText, numberFont, textBrush, (ImageSize - numberSize.Width) / 2f, 10);

        var initials = GetInitials(playerName);
        var initialsSize = graphics.MeasureString(initials, initialsFont);
        graphics.DrawString(
            initials,
            initialsFont,
            textBrush,
            (ImageSize - initialsSize.Width) / 2f,
            36);

        return bitmap;
    }
    public static string GetInitials(string playerName)
    {
        var parts = playerName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0)
        {
            return "?";
        }

        if (parts.Length == 1)
        {
            return parts[0].Length >= 2 ? parts[0][..2].ToUpperInvariant() : parts[0].ToUpperInvariant();
        }

        var first = parts[0][0];
        var last = parts[^1].TrimStart('\'', '"', '-');
        var lastInitial = last.Length > 0 ? last[0] : parts[^1][0];
        return $"{first}{lastInitial}".ToUpperInvariant();
    }
    private static Color Darken(Color color, float factor) => Color.FromArgb(color.A, (int)(color.R * (1f - factor)), (int)(color.G * (1f - factor)), (int)(color.B * (1f - factor)));

    private static Color GetTeamColor(string fifaCode)
    {
        var hash = fifaCode.ToUpperInvariant().Aggregate(0, (current, character) => (current * 31) + character);
        var hue = Math.Abs(hash) % 360;
        return ColorFromHsv(hue, 0.55, 0.42);
    }
    private static Color ColorFromHsv(double hue, double saturation, double value)
    {
        var chroma = value * saturation;
        var huePrime = hue / 60d;
        var x = chroma * (1 - Math.Abs(huePrime % 2 - 1));
        double r;
        double g;
        double b;

        if (huePrime < 1)
        {
            r = chroma;
            g = x;
            b = 0;
        }
        else if (huePrime < 2)
        {
            r = x;
            g = chroma;
            b = 0;
        }
        else if (huePrime < 3)
        {
            r = 0;
            g = chroma;
            b = x;
        }
        else if (huePrime < 4)
        {
            r = 0;
            g = x;
            b = chroma;
        }
        else if (huePrime < 5)
        {
            r = x;
            g = 0;
            b = chroma;
        }
        else
        {
            r = chroma;
            g = 0;
            b = x;
        }

        var adjustment = value - chroma;
        return Color.FromArgb(255, (int)Math.Round((r + adjustment) * 255), (int)Math.Round((g + adjustment) * 255), (int)Math.Round((b + adjustment) * 255));
    }
}
