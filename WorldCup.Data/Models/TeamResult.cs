using System.Text.Json.Serialization;
namespace WorldCup.Data.Models;

public sealed class TeamResult
{
    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("fifa_code")]
    public string FifaCode { get; set; } = string.Empty;

    [JsonPropertyName("games_played")]
    public int GamesPlayed { get; set; }

    [JsonPropertyName("wins")]
    public int Wins { get; set; }

    [JsonPropertyName("losses")]
    public int Losses { get; set; }

    [JsonPropertyName("draws")]
    public int Draws { get; set; }

    [JsonPropertyName("goals_for")]
    public int GoalsFor { get; set; }

    [JsonPropertyName("goals_against")]
    public int GoalsAgainst { get; set; }

    [JsonPropertyName("goal_differential")]
    public int GoalDifferential { get; set; }

    public string DisplayName => $"{Country.ToUpperInvariant()} ({FifaCode})";
}
