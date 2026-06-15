using System.Text.Json;
using WorldCup.Data;
namespace WorldCup.WinForms.Services;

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
    public Color AccentColor => ColorFromHex(Theme.AccentColor);
    public Color HeaderBackground => ColorFromHex(Theme.HeaderBackground);
    public Color ContentBackground => ColorFromHex(Theme.ContentBackground);
    public Color CardBackground => ColorFromHex(Theme.CardBackground);

    private static Color ColorFromHex(string hex)
    {
        hex = hex.TrimStart('#');
        if (hex.Length == 6)
        {
            return Color.FromArgb(
                Convert.ToInt32(hex[..2], 16),
                Convert.ToInt32(hex[2..4], 16),
                Convert.ToInt32(hex[4..6], 16));
        }

        return Color.Teal;
    }
}
