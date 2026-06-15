using WorldCup.Data.Models;
using WorldCup.Data.Services;
namespace WorldCup.Wpf.ViewModels;

public sealed class PlayerDetailsViewModel : ViewModelBase
{
    public PlayerDetailsViewModel(PlayerMatchStats stats)
    {
        Name = stats.Name;
        ShirtNumber = stats.ShirtNumber;
        Position = stats.Position;
        IsCaptain = stats.IsCaptain;
        Goals = stats.Goals;
        YellowCards = stats.YellowCards;
        ImagePath = PlayerImageResolver.GetPlayerImagePath(stats.FifaCode, stats.ShirtNumber, stats.Name);
    }
    public string Name { get; }
    public int ShirtNumber { get; }
    public string Position { get; }
    public string NumberAndPosition => $"#{ShirtNumber} — {Position}";
    public bool IsCaptain { get; }
    public int Goals { get; }
    public int YellowCards { get; }
    public string ImagePath { get; }
}
