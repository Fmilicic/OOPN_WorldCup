namespace WorldCup.Data.Models;

public sealed record PlayerRankingEntry
{
    public string Name { get; init; } = string.Empty;
    public int ShirtNumber { get; init; }
    public int Goals { get; init; }
    public int YellowCards { get; init; }
    public int Appearances { get; init; }
    public string FifaCode { get; init; } = string.Empty;

    public string Key => $"{ShirtNumber}|{Name}";
}
