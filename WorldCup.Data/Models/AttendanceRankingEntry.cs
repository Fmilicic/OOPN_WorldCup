namespace WorldCup.Data.Models;

public sealed class AttendanceRankingEntry
{
    public string Location { get; init; } = string.Empty;
    public int Attendance { get; init; }
    public string HomeTeam { get; init; } = string.Empty;
    public string AwayTeam { get; init; } = string.Empty;
    public int HomeGoals { get; init; }
    public int AwayGoals { get; init; }
}
