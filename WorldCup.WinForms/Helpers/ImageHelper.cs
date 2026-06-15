using System.Drawing;
using WorldCup.Data.Services;
namespace WorldCup.WinForms.Helpers;

public static class ImageHelper
{
    public static Image LoadPlayerImage(string fifaCode, int shirtNumber, string? playerName = null)
    {
        if (PlayerImageResolver.HasStoredPhoto(fifaCode, shirtNumber))
        {
            var photoPath = PlayerImageResolver.GetPlayerImageFilePath(fifaCode, shirtNumber);
            if (TryLoadClone(photoPath, out var storedPhoto))
            {
                return storedPhoto;
            }
        }

        var path = PlayerImageResolver.GetPlayerImagePath(fifaCode, shirtNumber, playerName);
        if (TryLoadClone(path, out var image))
        {
            return image;
        }

        return CreateFallbackImage();
    }
    private static bool TryLoadClone(string path, out Image image)
    {
        image = null!;
        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var loaded = Image.FromStream(stream);
            image = new Bitmap(loaded);
            return true;
        }
        catch
        {
            return false;
        }
    }
    private static Image CreateFallbackImage()
    {
        var path = PlayerImageFactory.EnsureDefaultPlaceholderFile();
        return TryLoadClone(path, out var fallback)
            ? fallback
            : new Bitmap(64, 64);
    }
    public const string RankingPictureColumnName = "picture";

    public static void DisposeGridPhotos(DataGridView grid)
    {
        if (grid.IsDisposed)
        {
            return;
        }

        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (column is not DataGridViewImageColumn imageColumn)
            {
                continue;
            }

            var columnIndex = imageColumn.Index;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                if (row.Cells[columnIndex].Value is Image image)
                {
                    row.Cells[columnIndex].Value = null;
                    image.Dispose();
                }
            }
        }
    }
}
