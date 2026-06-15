namespace WorldCup.Data.Models;

public sealed class SquadPlayer
{
    public string Name { get; init; } = string.Empty;
    public int ShirtNumber { get; init; }
    public string Position { get; init; } = string.Empty;
    public bool IsCaptain { get; init; }
    public string FifaCode { get; init; } = string.Empty;

    public string Key => $"{ShirtNumber}|{Name}";

    public static SquadPlayer FromPlayer(Player player, string fifaCode) => new()
    {
        Name = player.Name,
        ShirtNumber = player.ShirtNumber,
        Position = player.Position,
        IsCaptain = player.IsCaptain,
        FifaCode = fifaCode
    };
}
