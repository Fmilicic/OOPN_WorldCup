using WorldCup.Data.Configuration;
using WorldCup.Data.DataSources;
using WorldCup.Data.Enums;
using WorldCup.Data.Exceptions;
using WorldCup.Data.Models;
using WorldCup.Data.Persistence;
namespace WorldCup.Data.Services;

public sealed class WorldCupService
{
    private readonly IWorldCupDataSource _dataSource;
    private readonly PreferenceService _preferences;

    public WorldCupService(PreferenceService preferences, IWorldCupDataSource? dataSource = null)
    {
        _preferences = preferences;
        _dataSource = dataSource ?? CreateDataSource(DataLayerConfiguration.Load());
        PlayerPhotos = new PlayerPhotoFetchService();
    }
    public PreferenceService Preferences => _preferences;
    public PlayerPhotoFetchService PlayerPhotos { get; }

    public Task<IReadOnlyList<TeamResult>> GetTeamsAsync(Championship championship, CancellationToken cancellationToken = default) =>
        _dataSource.GetTeamsAsync(championship, cancellationToken);

    public Task<IReadOnlyList<Match>> GetMatchesByCountryAsync(Championship championship, string fifaCode, CancellationToken cancellationToken = default) =>
        _dataSource.GetMatchesByCountryAsync(championship, fifaCode, cancellationToken);

    public async Task<IReadOnlyList<SquadPlayer>> GetSquadFromFirstMatchAsync(
        Championship championship,
        string fifaCode,
        CancellationToken cancellationToken = default)
    {
        var matches = await _dataSource.GetMatchesByCountryAsync(championship, fifaCode, cancellationToken).ConfigureAwait(false);
        var firstMatch = matches.OrderBy(match => match.DateTime).FirstOrDefault()
            ?? throw new WorldCupDataException("No matches were found for the selected team.");

        var statistics = firstMatch.GetStatisticsForTeam(fifaCode)
            ?? throw new WorldCupDataException("Squad data was not available for the selected team.");

        return statistics.StartingEleven
            .Concat(statistics.Substitutes)
            .Select(player => SquadPlayer.FromPlayer(player, fifaCode))
            .GroupBy(player => player.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(player => player.ShirtNumber)
            .ToList();
    }
    public async Task<IReadOnlyList<PlayerRankingEntry>> GetPlayerRankingsAsync(
        Championship championship,
        string fifaCode,
        CancellationToken cancellationToken = default)
    {
        var matches = await _dataSource.GetMatchesByCountryAsync(championship, fifaCode, cancellationToken).ConfigureAwait(false);
        var stats = new Dictionary<string, PlayerRankingEntry>(StringComparer.OrdinalIgnoreCase);

        foreach (var match in matches)
        {
            var teamStats = match.GetStatisticsForTeam(fifaCode);
            if (teamStats is null)
            {
                continue;
            }

            var participants = teamStats.StartingEleven.Concat(teamStats.Substitutes);
            foreach (var player in participants)
            {
                if (!stats.TryGetValue(player.Key, out var entry))
                {
                    entry = new PlayerRankingEntry
                    {
                        Name = player.Name,
                        ShirtNumber = player.ShirtNumber,
                        FifaCode = fifaCode
                    };
                }

                stats[player.Key] = entry with { Appearances = entry.Appearances + 1 };
            }

            foreach (var matchEvent in match.GetEventsForTeam(fifaCode))
            {
                var playerEntry = stats.Values.FirstOrDefault(player =>
                    string.Equals(player.Name, matchEvent.Player, StringComparison.OrdinalIgnoreCase));
                if (playerEntry is null)
                {
                    continue;
                }

                var current = stats[playerEntry.Key];
                if (matchEvent.TypeOfEvent.Contains("goal", StringComparison.OrdinalIgnoreCase) &&
                    !matchEvent.TypeOfEvent.Contains("goal-own", StringComparison.OrdinalIgnoreCase))
                {
                    stats[playerEntry.Key] = current with { Goals = current.Goals + 1 };
                    current = stats[playerEntry.Key];
                }

                if (matchEvent.TypeOfEvent.Contains("yellow-card", StringComparison.OrdinalIgnoreCase))
                {
                    stats[playerEntry.Key] = current with { YellowCards = current.YellowCards + 1 };
                }
            }
        }

        return stats.Values.ToList();
    }
    public async Task<IReadOnlyList<TeamResult>> GetOpponentsAsync(
        Championship championship,
        string fifaCode,
        CancellationToken cancellationToken = default)
    {
        var teams = await GetTeamsAsync(championship, cancellationToken).ConfigureAwait(false);
        var matches = await _dataSource.GetMatchesByCountryAsync(championship, fifaCode, cancellationToken).ConfigureAwait(false);
        var opponentCodes = matches
            .Select(match => string.Equals(match.HomeTeam.Code, fifaCode, StringComparison.OrdinalIgnoreCase)
                ? match.AwayTeam.Code
                : match.HomeTeam.Code)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return teams
            .Where(team => opponentCodes.Contains(team.FifaCode))
            .OrderBy(team => team.Country)
            .ToList();
    }
    public static PlayerMatchStats BuildPlayerMatchStats(Match match, string fifaCode, Player player)
    {
        var goals = 0;
        var yellowCards = 0;
        foreach (var matchEvent in match.GetEventsForTeam(fifaCode))
        {
            if (!string.Equals(matchEvent.Player, player.Name, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (matchEvent.TypeOfEvent.Contains("goal", StringComparison.OrdinalIgnoreCase) &&
                !matchEvent.TypeOfEvent.Contains("goal-own", StringComparison.OrdinalIgnoreCase))
            {
                goals++;
            }

            if (matchEvent.TypeOfEvent.Contains("yellow-card", StringComparison.OrdinalIgnoreCase))
            {
                yellowCards++;
            }
        }

        return new PlayerMatchStats
        {
            Name = player.Name,
            ShirtNumber = player.ShirtNumber,
            Position = player.Position,
            IsCaptain = player.IsCaptain,
            FifaCode = fifaCode,
            Goals = goals,
            YellowCards = yellowCards
        };
    }
    public async Task<IReadOnlyList<AttendanceRankingEntry>> GetAttendanceRankingsAsync(
        Championship championship,
        string fifaCode,
        CancellationToken cancellationToken = default)
    {
        var matches = await _dataSource.GetMatchesByCountryAsync(championship, fifaCode, cancellationToken).ConfigureAwait(false);
        return matches
            .OrderByDescending(match => match.AttendanceValue)
            .Select(match => new AttendanceRankingEntry
            {
                Location = match.Location,
                Attendance = match.AttendanceValue,
                HomeTeam = match.HomeTeam.Country,
                AwayTeam = match.AwayTeam.Country,
                HomeGoals = match.HomeTeam.Goals,
                AwayGoals = match.AwayTeam.Goals
            })
            .ToList();
    }
    public static WorldCupService CreateDefault()
    {
        WorldCupPaths.InitializeFromBaseDirectory(AppContext.BaseDirectory);
        PlayerImageFactory.EnsureDefaultPlaceholderFile();
        return new WorldCupService(new PreferenceService());
    }
    private static IWorldCupDataSource CreateDataSource(DataLayerConfiguration configuration) => configuration.DataSourceMode == DataSourceMode.JsonFile ? new JsonWorldCupDataSource() : new ApiWorldCupDataSource();
}
