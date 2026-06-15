using System.Text.Json.Serialization;
namespace WorldCup.Data.Models;

public sealed class Match
{
    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [JsonPropertyName("attendance")]
    public string Attendance { get; set; } = string.Empty;

    [JsonPropertyName("datetime")]
    public DateTime DateTime { get; set; }

    [JsonPropertyName("home_team_country")]
    public string HomeTeamCountry { get; set; } = string.Empty;

    [JsonPropertyName("away_team_country")]
    public string AwayTeamCountry { get; set; } = string.Empty;

    [JsonPropertyName("home_team")]
    public MatchTeamScore HomeTeam { get; set; } = new();

    [JsonPropertyName("away_team")]
    public MatchTeamScore AwayTeam { get; set; } = new();

    [JsonPropertyName("home_team_events")]
    public List<MatchEvent> HomeTeamEvents { get; set; } = [];

    [JsonPropertyName("away_team_events")]
    public List<MatchEvent> AwayTeamEvents { get; set; } = [];

    [JsonPropertyName("home_team_statistics")]
    public TeamMatchStatistics? HomeTeamStatistics { get; set; }

    [JsonPropertyName("away_team_statistics")]
    public TeamMatchStatistics? AwayTeamStatistics { get; set; }

    public int AttendanceValue => int.TryParse(Attendance, out var value) ? value : 0;

    public bool InvolvesTeam(string fifaCode) => string.Equals(HomeTeam.Code, fifaCode, StringComparison.OrdinalIgnoreCase) || string.Equals(AwayTeam.Code, fifaCode, StringComparison.OrdinalIgnoreCase);

    public int GetGoalsForTeam(string fifaCode) => string.Equals(HomeTeam.Code, fifaCode, StringComparison.OrdinalIgnoreCase) ? HomeTeam.Goals : AwayTeam.Goals;

    public TeamMatchStatistics? GetStatisticsForTeam(string fifaCode)
    {
        if (string.Equals(HomeTeam.Code, fifaCode, StringComparison.OrdinalIgnoreCase))
        {
            return HomeTeamStatistics;
        }

        if (string.Equals(AwayTeam.Code, fifaCode, StringComparison.OrdinalIgnoreCase))
        {
            return AwayTeamStatistics;
        }
        return null;
    }
    public List<MatchEvent> GetEventsForTeam(string fifaCode) => string.Equals(HomeTeam.Code, fifaCode, StringComparison.OrdinalIgnoreCase) ? HomeTeamEvents : AwayTeamEvents;
}
