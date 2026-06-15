namespace WorldCup.Data.Models;

public sealed class WpfDisplaySettings
{
    public bool Fullscreen { get; set; }
    public string Resolution { get; set; } = "1280x720";
    public bool IsSet { get; set; }

    public (int Width, int Height) ParseResolution()
    {
        var parts = Resolution.Split('x', 'X');
        if (parts.Length == 2 && int.TryParse(parts[0], out var width) && int.TryParse(parts[1], out var height)) return (width, height);

        return (1280, 720);
    }
}
