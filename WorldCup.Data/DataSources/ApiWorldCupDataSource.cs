using System.Text.Json;
using WorldCup.Data.Enums;
using WorldCup.Data.Exceptions;
using WorldCup.Data.Models;
namespace WorldCup.Data.DataSources;

public sealed class ApiWorldCupDataSource : IWorldCupDataSource, IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly bool _useHttpFallback;

    public ApiWorldCupDataSource(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient();
        _useHttpFallback = httpClient is null;
        _httpClient.BaseAddress = new Uri("https://worldcup-vua.nullbit.hr/");
    }
    public async Task<IReadOnlyList<TeamResult>> GetTeamsAsync(Championship championship, CancellationToken cancellationToken = default)
    {
        var path = $"{GetPrefix(championship)}/teams/results";
        return await GetAsync<List<TeamResult>>(path, cancellationToken).ConfigureAwait(false) ?? throw new WorldCupDataException("Team results could not be loaded.");
    }
    public async Task<IReadOnlyList<Match>> GetMatchesAsync(Championship championship, CancellationToken cancellationToken = default)
    {
        var path = $"{GetPrefix(championship)}/matches";
        return await GetAsync<List<Match>>(path, cancellationToken).ConfigureAwait(false) ?? throw new WorldCupDataException("Matches could not be loaded.");
    }
    public async Task<IReadOnlyList<Match>> GetMatchesByCountryAsync(Championship championship, string fifaCode, CancellationToken cancellationToken = default)
    {
        var path = $"{GetPrefix(championship)}/matches/country?fifa_code={Uri.EscapeDataString(fifaCode)}";
        return await GetAsync<List<Match>>(path, cancellationToken).ConfigureAwait(false) ?? throw new WorldCupDataException("Country matches could not be loaded.");
    }
    private async Task<T?> GetAsync<T>(string relativePath, CancellationToken cancellationToken)
    {
        try
        {
            return await FetchAsync<T>(relativePath, cancellationToken).ConfigureAwait(false);
        }
        catch (WorldCupDataException) when (_useHttpFallback)
        {
            return await FetchAsync<T>(relativePath, cancellationToken, useHttp: true).ConfigureAwait(false);
        }
    }
    private async Task<T?> FetchAsync<T>(string relativePath, CancellationToken cancellationToken, bool useHttp = false)
    {
        var baseUrl = useHttp ? "http://worldcup-vua.nullbit.hr/" : "https://worldcup-vua.nullbit.hr/";

        try
        {
            var url = new Uri(new Uri(baseUrl), relativePath);
            await using var stream = await _httpClient.GetStreamAsync(url, cancellationToken).ConfigureAwait(false);
            return await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            throw new WorldCupDataException("A network error occurred while loading World Cup data.", ex);
        }
    }
    private static string GetPrefix(Championship championship) => championship == Championship.Men ? "men" : "women";

    public void Dispose() => _httpClient.Dispose();
}
