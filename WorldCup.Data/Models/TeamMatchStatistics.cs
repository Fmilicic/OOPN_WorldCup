using System.Text.Json.Serialization;
namespace WorldCup.Data.Models;

public sealed class TeamMatchStatistics
{
    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("starting_eleven")]
    public List<Player> StartingEleven { get; set; } = [];

    [JsonPropertyName("substitutes")]
    public List<Player> Substitutes { get; set; } = [];
}
