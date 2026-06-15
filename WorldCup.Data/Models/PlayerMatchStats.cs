namespace WorldCup.Data.Models;

public sealed class PlayerMatchStats
{
    public string Name { get; init; } = string.Empty;
    public int ShirtNumber { get; init; }
    public string Position { get; init; } = string.Empty;
    public bool IsCaptain { get; init; }
    public string FifaCode { get; init; } = string.Empty;
    public int Goals { get; init; }
    public int YellowCards { get; init; }
}
