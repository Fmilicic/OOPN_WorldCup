using System.Text.Json;
using WorldCup.Data.Exceptions;
using WorldCup.Data.Models;
namespace WorldCup.Data.Services;

public static class PlayerPhotoRequestBuilder
{
    public static IReadOnlyList<PlayerPhotoRequest> FromSquad(IEnumerable<SquadPlayer> squad) => Deduplicate(squad.Select(player => new PlayerPhotoRequest(player.FifaCode, player.ShirtNumber, player.Name)));

    public static IReadOnlyList<PlayerPhotoRequest> FromMatchStartingEleven(
        Match match,
        string firstTeamCode,
        string secondTeamCode) =>
        Deduplicate(new[] { firstTeamCode, secondTeamCode }.Distinct(StringComparer.OrdinalIgnoreCase).SelectMany(code => FromTeamStartingEleven(match, code)));

    public static IReadOnlyList<PlayerPhotoRequest> Deduplicate(IEnumerable<PlayerPhotoRequest> players) => players.GroupBy(player => $"{player.FifaCode.ToUpperInvariant()}|{player.ShirtNumber}", StringComparer.OrdinalIgnoreCase).Select(group => group.First()).ToList();

    public static int CountMissingPhotos(
        IEnumerable<PlayerPhotoRequest> players,
        PlayerPhotoFetchService fetchService) =>
        players.Count(player => fetchService.NeedsFetch(player.FifaCode, player.ShirtNumber));

    private static IEnumerable<PlayerPhotoRequest> FromTeamStartingEleven(Match match, string fifaCode)
    {
        var statistics = match.GetStatisticsForTeam(fifaCode);
        if (statistics is null)
        {
            yield break;
        }

        foreach (var player in statistics.StartingEleven)
        {
            yield return new PlayerPhotoRequest(fifaCode, player.ShirtNumber, player.Name);
        }
    }
}
