using System.Drawing;
namespace WorldCup.Data.Services;

public static class PlayerImageResolver
{
    public static string GetPlayerImageFilePath(string fifaCode, int shirtNumber)
    {
        var relativePath = Path.Combine("Resources", "Players", fifaCode.ToUpperInvariant(), $"{shirtNumber}.jpg");
        return WorldCupPaths.Resolve(relativePath);
    }
    public static bool HasStoredPhoto(string fifaCode, int shirtNumber)
    {
        var path = GetPlayerImageFilePath(fifaCode, shirtNumber);
        return File.Exists(path) && IsValidImageFile(path);
    }
    private static bool IsValidImageFile(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            using var image = Image.FromStream(stream);
            return image.Width > 0 && image.Height > 0;
        }
        catch
        {
            TryDeleteInvalidFile(path);
            return false;
        }
    }
    private static void TryDeleteInvalidFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
        }
    }
    public static string GetPlaceholderFilePath(string fifaCode, int shirtNumber)
    {
        var relativePath = Path.Combine("UserData", "PlayerPlaceholders", fifaCode.ToUpperInvariant(), $"{shirtNumber}.png");
        return WorldCupPaths.Resolve(relativePath);
    }
    public static string GetPlayerImagePath(string fifaCode, int shirtNumber, string? playerName = null)
    {
        if (HasStoredPhoto(fifaCode, shirtNumber))
        {
            return GetPlayerImageFilePath(fifaCode, shirtNumber);
        }

        if (!string.IsNullOrWhiteSpace(playerName))
        {
            return PlayerImageFactory.EnsurePlayerPlaceholderFile(fifaCode, shirtNumber, playerName);
        }

        return PlayerImageFactory.EnsureDefaultPlaceholderFile();
    }
    public static string GetDefaultImagePath()
    {
        var relativePath = Path.Combine("Resources", "Players", "_default.png");
        return WorldCupPaths.Resolve(relativePath);
    }
}
