using WorldCup.Data.Enums;
namespace WorldCup.Data.Models;

public sealed class UserSettings
{
    public Championship Championship { get; set; } = Championship.Men;
    public AppLanguage Language { get; set; } = AppLanguage.English;
    public bool IsSet { get; set; }
}
