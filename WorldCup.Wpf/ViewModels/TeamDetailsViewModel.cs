using WorldCup.Data.Models;
namespace WorldCup.Wpf.ViewModels;

public sealed class TeamDetailsViewModel : ViewModelBase
{
    public TeamDetailsViewModel(TeamResult team)
    {
        Country = team.Country;
        FifaCode = team.FifaCode;
        GamesPlayed = team.GamesPlayed;
        Wins = team.Wins;
        Losses = team.Losses;
        Draws = team.Draws;
        GoalsFor = team.GoalsFor;
        GoalsAgainst = team.GoalsAgainst;
        GoalDifferential = team.GoalDifferential;
    }
    public string Country { get; }
    public string FifaCode { get; }
    public int GamesPlayed { get; }
    public int Wins { get; }
    public int Losses { get; }
    public int Draws { get; }
    public int GoalsFor { get; }
    public int GoalsAgainst { get; }
    public int GoalDifferential { get; }
}
