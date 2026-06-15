using System.Text.Json.Serialization;
namespace WorldCup.Data.Models;

public sealed class MatchTeamScore
{
    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("goals")]
    public int Goals { get; set; }
}
