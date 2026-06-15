using System.IO;
using System.Text.Json;
using System.Windows.Media;
using WorldCup.Data;
namespace WorldCup.Wpf.Services;

public sealed class ThemeDefinition
{
    public string AccentColor { get; set; } = "#1B4D3E";
    public string HeaderBackground { get; set; } = "#0F2A22";
    public string ContentBackground { get; set; } = "#F4F7F6";
    public string CardBackground { get; set; } = "#FFFFFF";
    public string Title { get; set; } = "World Cup Statistics";
    public string Subtitle { get; set; } = string.Empty;
}
public sealed class ThemeService
{
    public ThemeDefinition Theme { get; private set; } = new();

    public void Load()
    {
        var path = WorldCupPaths.Resolve("theme.json");
        if (!File.Exists(path))
        {
            return;
        }

        var json = File.ReadAllText(path);
        Theme = JsonSerializer.Deserialize<ThemeDefinition>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new ThemeDefinition();
    }
    public Brush AccentBrush => CreateBrush(Theme.AccentColor);
    public Brush HeaderBrush => CreateBrush(Theme.HeaderBackground);
    public Brush ContentBrush => CreateBrush(Theme.ContentBackground);
    public Brush CardBrush => CreateBrush(Theme.CardBackground);

    private static SolidColorBrush CreateBrush(string hex)
    {
        hex = hex.TrimStart('#');
        if (hex.Length != 6)
        {
            return Brushes.Teal;
        }

        var color = Color.FromRgb(Convert.ToByte(hex[..2], 16), Convert.ToByte(hex[2..4], 16),Convert.ToByte(hex[4..6], 16));
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
