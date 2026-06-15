using System.Text.Json;
using WorldCup.Data.Enums;
using WorldCup.Data.Exceptions;
using WorldCup.Data.Models;
namespace WorldCup.Data.DataSources;

public sealed class JsonWorldCupDataSource : IWorldCupDataSource
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public Task<IReadOnlyList<TeamResult>> GetTeamsAsync(Championship championship, CancellationToken cancellationToken = default) => ReadTeamsAsync(GetFilePath(championship, "teams", "results.json"), cancellationToken);

    public Task<IReadOnlyList<Match>> GetMatchesAsync(Championship championship, CancellationToken cancellationToken = default) => ReadMatchesAsync(GetFilePath(championship, "matches.json"), cancellationToken);

    public async Task<IReadOnlyList<Match>> GetMatchesByCountryAsync(Championship championship, string fifaCode, CancellationToken cancellationToken = default)
    {
        var dedicatedPath = GetFilePath(championship, $"matches-country-{fifaCode.ToUpperInvariant()}.json");
        if (File.Exists(dedicatedPath))
        {
            return await ReadMatchesAsync(dedicatedPath, cancellationToken).ConfigureAwait(false);
        }

        var matches = await ReadMatchesAsync(GetFilePath(championship, "matches.json"), cancellationToken).ConfigureAwait(false);
        return matches.Where(match => match.InvolvesTeam(fifaCode)).ToList();
    }
    private static string GetFilePath(Championship championship, params string[] segments)
    {
        var prefix = championship == Championship.Men ? "men" : "women";
        return WorldCupPaths.Resolve(Path.Combine("Data", "Json", prefix, Path.Combine(segments)));
    }
    private static async Task<IReadOnlyList<TeamResult>> ReadTeamsAsync(string path, CancellationToken cancellationToken)
    {
        var teams = await ReadJsonAsync<List<TeamResult>>(path, cancellationToken).ConfigureAwait(false);
        return teams;
    }
    private static async Task<IReadOnlyList<Match>> ReadMatchesAsync(string path, CancellationToken cancellationToken)
    {
        var matches = await ReadJsonAsync<List<Match>>(path, cancellationToken).ConfigureAwait(false);
        return matches;
    }
    private static async Task<T> ReadJsonAsync<T>(string path, CancellationToken cancellationToken) where T : class
    {
        if (!File.Exists(path))
        {
            throw new WorldCupDataException($"JSON data file was not found: {path}");
        }

        try
        {
            await using var stream = File.OpenRead(path);
            var data = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken).ConfigureAwait(false);
            return data ?? throw new WorldCupDataException($"JSON data file could not be parsed: {path}");
        }
        catch (WorldCupDataException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new WorldCupDataException($"Failed to read JSON data from {path}.", ex);
        }
    }
}
