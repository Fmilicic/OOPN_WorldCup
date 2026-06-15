using System.Text.Json.Serialization;
namespace WorldCup.Data.Models;

public sealed class Player
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("shirt_number")]
    public int ShirtNumber { get; set; }

    [JsonPropertyName("position")]
    public string Position { get; set; } = string.Empty;

    [JsonPropertyName("captain")]
    public bool Captain { get; set; }

    public string Key => $"{ShirtNumber}|{Name}";

    public bool IsCaptain => Captain;
}
