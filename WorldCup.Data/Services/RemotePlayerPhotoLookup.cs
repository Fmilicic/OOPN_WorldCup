using System.Globalization;
using System.Text.Json;
namespace WorldCup.Data.Services;

internal static class RemotePlayerPhotoLookup
{
    private static readonly HttpClient HttpClient = CreateClient();

    private static readonly IReadOnlyDictionary<string, string> CountryNames =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ARG"] = "Argentina",
            ["AUS"] = "Australia",
            ["BEL"] = "Belgium",
            ["BRA"] = "Brazil",
            ["COL"] = "Colombia",
            ["CRC"] = "Costa Rica",
            ["CRO"] = "Croatia",
            ["DEN"] = "Denmark",
            ["EGY"] = "Egypt",
            ["ENG"] = "England",
            ["ESP"] = "Spain",
            ["FRA"] = "France",
            ["GER"] = "Germany",
            ["IRN"] = "Iran",
            ["ISL"] = "Iceland",
            ["JPN"] = "Japan",
            ["KOR"] = "Korea",
            ["KSA"] = "Saudi",
            ["MAR"] = "Morocco",
            ["MEX"] = "Mexico",
            ["NGA"] = "Nigeria",
            ["PAN"] = "Panama",
            ["PER"] = "Peru",
            ["POL"] = "Poland",
            ["POR"] = "Portugal",
            ["RUS"] = "Russia",
            ["SEN"] = "Senegal",
            ["SRB"] = "Serbia",
            ["SUI"] = "Switzerland",
            ["SWE"] = "Sweden",
            ["TUN"] = "Tunisia",
            ["URU"] = "Uruguay"
        };

    public static async Task<string?> ResolveImageUrlAsync(string playerName, string fifaCode, CancellationToken cancellationToken)
    {
        foreach (var term in PlayerNameMatcher.GetSearchTerms(playerName))
        {
            var wikidataUrl = await TryWikidataAsync(term, fifaCode, cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(wikidataUrl))
            {
                return wikidataUrl;
            }

            var directWikipediaUrl = await GetWikipediaThumbnailAsync(term, cancellationToken).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(directWikipediaUrl))
            {
                return directWikipediaUrl;
            }
        }

        foreach (var term in PlayerNameMatcher.GetSearchTerms(playerName).Take(4))
        {
            foreach (var query in new[] { $"{term} footballer", term })
            {
                foreach (var title in await OpenSearchWikipediaAsync(query, cancellationToken).ConfigureAwait(false))
                {
                    if (!IsLikelyFootballArticle(title, term))
                    {
                        continue;
                    }

                    var thumbnailUrl = await GetWikipediaThumbnailAsync(title, cancellationToken).ConfigureAwait(false);

                    if (!string.IsNullOrWhiteSpace(thumbnailUrl))
                    {
                        return thumbnailUrl;
                    }
                }
            }
        }
        return null;
    }
    public static Task<string?> ResolveWikipediaTitleImageAsync(string wikipediaTitle, CancellationToken cancellationToken) => GetWikipediaThumbnailAsync(wikipediaTitle, cancellationToken);

    private static async Task<string?> TryWikidataAsync(
        string search,
        string fifaCode,
        CancellationToken cancellationToken)

    {

        var results = await SearchWikidataEntitiesAsync(search, cancellationToken).ConfigureAwait(false);

        foreach (var result in results.OrderByDescending(result => ScoreEntity(result, fifaCode)))
        {
            foreach (var commonsFile in await GetCommonsFileNamesAsync(result.Id, cancellationToken).ConfigureAwait(false))

            {
                return BuildCommonsUrl(commonsFile);
            }

            var wikipediaTitle = await GetEnglishWikipediaTitleAsync(result.Id, cancellationToken).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(wikipediaTitle))
            {
                var thumbnailUrl = await GetWikipediaThumbnailAsync(wikipediaTitle, cancellationToken).ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(thumbnailUrl))
                {
                    return thumbnailUrl;
                }
            }
        }
        return null;

    }
    private static int ScoreEntity(WikidataSearchResult result, string fifaCode)
    {
        var score = IsAssociationFootballPlayer(result) ? 10 : 0;
        if (CountryNames.TryGetValue(fifaCode, out var country) &&
            result.Description.Contains(country, StringComparison.OrdinalIgnoreCase))
        {
            score += 5;
        }
        return score;
    }
    private static bool IsAssociationFootballPlayer(WikidataSearchResult result)

    {
        if (string.IsNullOrWhiteSpace(result.Description))

        {
            return false;
        }
        var description = result.Description.ToLowerInvariant();
        return description.Contains("association football", StringComparison.Ordinal) || description.Contains("football player", StringComparison.Ordinal) || description.Contains("footballer", StringComparison.Ordinal);
    }
    private static bool IsLikelyFootballArticle(string title, string playerTerm)
    {
        if (title.Contains("football", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        return title.Contains(playerTerm, StringComparison.OrdinalIgnoreCase);
    }
    private static async Task<IReadOnlyList<WikidataSearchResult>> SearchWikidataEntitiesAsync(string search, CancellationToken cancellationToken)
    {

        var url = "https://www.wikidata.org/w/api.php?action=wbsearchentities&format=json&language=en&type=item&limit=5&search=" + Uri.EscapeDataString(search);

        using var document = await GetJsonDocumentAsync(url, cancellationToken).ConfigureAwait(false);

        if (!document.RootElement.TryGetProperty("search", out var results) || results.GetArrayLength() == 0)
        {
            return [];
        }

        var parsed = new List<WikidataSearchResult>();
        foreach (var result in results.EnumerateArray())
        {
            if (!result.TryGetProperty("id", out var idElement))
            {
                continue;
            }

            var id = idElement.GetString();
            if (string.IsNullOrWhiteSpace(id))
            {
                continue;
            }

            var label = result.TryGetProperty("label", out var labelElement)
                ? labelElement.GetString() ?? string.Empty
                : string.Empty;

            var description = result.TryGetProperty("description", out var descriptionElement)
                ? descriptionElement.GetString() ?? string.Empty
                : string.Empty;

            parsed.Add(new WikidataSearchResult(id, label, description));
        }
        return parsed;
    }
    private static async Task<IReadOnlyList<string>> GetCommonsFileNamesAsync(string entityId, CancellationToken cancellationToken)
    {
        var url = $"https://www.wikidata.org/w/api.php?action=wbgetentities&format=json&props=claims&ids={Uri.EscapeDataString(entityId)}";

        using var document = await GetJsonDocumentAsync(url, cancellationToken).ConfigureAwait(false);

        if (!document.RootElement.TryGetProperty("entities", out var entities) ||
            !entities.TryGetProperty(entityId, out var entity) ||
            !entity.TryGetProperty("claims", out var claims) ||
            !claims.TryGetProperty("P18", out var images))

        {
            return [];
        }
        var fileNames = new List<string>();
        foreach (var image in images.EnumerateArray())
        {
            if (!image.TryGetProperty("mainsnak", out var mainsnak) ||
                !mainsnak.TryGetProperty("datavalue", out var dataValue) ||
                !dataValue.TryGetProperty("value", out var valueElement))
            {
                continue;
            }
            var fileName = valueElement.GetString();
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                fileNames.Add(fileName);
            }
        }
        return fileNames;
    }
    private static async Task<string?> GetEnglishWikipediaTitleAsync(string entityId, CancellationToken cancellationToken)
    {
        var url = $"https://www.wikidata.org/w/api.php?action=wbgetentities&format=json&props=sitelinks&sitefilter=enwiki&ids={Uri.EscapeDataString(entityId)}";

        using var document = await GetJsonDocumentAsync(url, cancellationToken).ConfigureAwait(false);

        if (
            !document.RootElement.TryGetProperty("entities", out var entities) ||
            !entities.TryGetProperty(entityId, out var entity) ||
            !entity.TryGetProperty("sitelinks", out var sitelinks) ||
            !sitelinks.TryGetProperty("enwiki", out var englishLink) ||
            !englishLink.TryGetProperty("title", out var titleElement)
            )
        {
            return null;
        }
        return titleElement.GetString();
    }
    private static async Task<IReadOnlyList<string>> OpenSearchWikipediaAsync(
        string query,
        CancellationToken cancellationToken)
    {
        var url = "https://en.wikipedia.org/w/api.php?action=opensearch&format=json&limit=5&search=" + Uri.EscapeDataString(query);
        using var document = await GetJsonDocumentAsync(url, cancellationToken).ConfigureAwait(false);
        if (document.RootElement.ValueKind != JsonValueKind.Array || document.RootElement.GetArrayLength() < 2)
        {
            return [];
        }
        var titles = document.RootElement[1];
        if (titles.ValueKind != JsonValueKind.Array)
        {
            return [];
        }
        return titles.EnumerateArray().Select(title => title.GetString()).Where(title => !string.IsNullOrWhiteSpace(title)).Cast<string>().ToList();
    }
    private static async Task<string?> GetWikipediaThumbnailAsync(string title, CancellationToken cancellationToken)
    {
        var url = "https://en.wikipedia.org/w/api.php?action=query&format=json&redirects=1&prop=pageimages&pithumbsize=320&titles=" + Uri.EscapeDataString(title);
        using var document = await GetJsonDocumentAsync(url, cancellationToken).ConfigureAwait(false);
        if (!document.RootElement.TryGetProperty("query", out var query) ||
            !query.TryGetProperty("pages", out var pages))
        {
            return null;
        }
        foreach (var page in pages.EnumerateObject())
        {
            if (page.Value.TryGetProperty("thumbnail", out var thumbnail) &&
                thumbnail.TryGetProperty("source", out var source))
            {
                return source.GetString();
            }
        }
        return null;
    }
    private static string BuildCommonsUrl(string fileName) =>"https://commons.wikimedia.org/wiki/Special:FilePath/" + Uri.EscapeDataString(fileName.Replace(' ', '_')) + "?width=256";
    internal static async Task<JsonDocument> GetJsonDocumentAsync(string url, CancellationToken cancellationToken)
    {
        using var response = await HttpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
    }
    private static HttpClient CreateClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("WorldCupStatistics/1.0 (university project; local photo fetch)");
        return client;
    }
    private sealed record WikidataSearchResult(string Id, string Label, string Description);
}
