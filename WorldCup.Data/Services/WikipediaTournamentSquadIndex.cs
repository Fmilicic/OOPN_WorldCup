using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using WorldCup.Data.Enums;
namespace WorldCup.Data.Services;

internal sealed class WikipediaTournamentSquadIndex
{
    private static readonly HashSet<string> IgnoredCountrySections = new(StringComparer.OrdinalIgnoreCase)
    {
        "Age",
        "Player_representation_by_league_system",
        "Player_representation_by_club",
        "Player_representation_by_club_confederation",
        "Coaches_representation_by_country"
    };

    private static readonly Regex CountryHeaderRegex = new(
        "<h3 id=\"([^\"]+)\">",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex PlayerRowRegex = new(
        "<tr class=\"nat-fs-player\">\\s*<td>(\\d+)\\s*</td>[\\s\\S]*?data-sort-value=\"([^\"]+)\" scope=\"row\"><a href=\"/wiki/[^\"]+\" title=\"([^\"]+)\"",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly Dictionary<string, Dictionary<int, string>> _titlesByCountryAndNumber = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, List<SquadEntry>> _entriesByCountry = new(StringComparer.OrdinalIgnoreCase);

    public static async Task<WikipediaTournamentSquadIndex?> LoadAsync(
        Championship championship,
        CancellationToken cancellationToken)
    {
        var cachePath = GetCachePath(championship);
        if (File.Exists(cachePath))
        {
            try
            {
                await using var stream = File.OpenRead(cachePath);
                var cached = await JsonSerializer.DeserializeAsync<CachedSquadIndex>(stream, cancellationToken: cancellationToken)
                    .ConfigureAwait(false);
                if (cached?.Countries.Count > 0)
                {
                    return FromCached(cached);
                }
            }
            catch
            {
            }
        }

        var pageTitle = championship == Championship.Men
            ? "2018 FIFA World Cup squads"
            : "2019 FIFA Women's World Cup squads";

        var html = await FetchParsedPageHtmlAsync(pageTitle, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(html))
        {
            return null;
        }

        var index = Parse(html);
        await index.SaveAsync(cachePath, cancellationToken).ConfigureAwait(false);
        return index;
    }
    public string? TryResolveWikipediaTitle(string fifaCode, int shirtNumber, string apiName)
    {
        if (!FifaCountryMap.TryGetCountry(fifaCode, out var countrySlug))
        {
            return null;
        }

        if (_titlesByCountryAndNumber.TryGetValue(countrySlug, out var byNumber) &&
            byNumber.TryGetValue(shirtNumber, out var numberedTitle))
        {
            return numberedTitle;
        }

        if (!_entriesByCountry.TryGetValue(countrySlug, out var entries))
        {
            return null;
        }

        var apiKeys = PlayerNameMatcher.BuildKeys(apiName);
        foreach (var entry in entries)
        {
            if (apiKeys.Overlaps(entry.MatchKeys))
            {
                return entry.WikipediaTitle;
            }
        }

        return null;
    }
    private static WikipediaTournamentSquadIndex FromCached(CachedSquadIndex cached)
    {
        var index = new WikipediaTournamentSquadIndex();
        foreach (var (country, players) in cached.Countries)
        {
            var byNumber = new Dictionary<int, string>();
            var entries = new List<SquadEntry>();
            foreach (var player in players)
            {
                byNumber[player.ShirtNumber] = player.WikipediaTitle;
                entries.Add(new SquadEntry(player.ShirtNumber, player.WikipediaTitle, player.SortValue, PlayerNameMatcher.BuildKeysFromSortAndTitle(player.SortValue, player.WikipediaTitle)));
            }

            index._titlesByCountryAndNumber[country] = byNumber;
            index._entriesByCountry[country] = entries;
        }

        return index;
    }
    private static WikipediaTournamentSquadIndex Parse(string html)
    {
        var index = new WikipediaTournamentSquadIndex();
        var headers = CountryHeaderRegex.Matches(html);
        for (var sectionIndex = 0; sectionIndex < headers.Count; sectionIndex++)
        {
            var countrySlug = headers[sectionIndex].Groups[1].Value;
            if (IgnoredCountrySections.Contains(countrySlug))
            {
                continue;
            }

            var sectionStart = headers[sectionIndex].Index + headers[sectionIndex].Length;
            var sectionEnd = sectionIndex + 1 < headers.Count ? headers[sectionIndex + 1].Index : html.Length;
            var sectionHtml = html[sectionStart..sectionEnd];

            var byNumber = new Dictionary<int, string>();
            var entries = new List<SquadEntry>();
            foreach (Match match in PlayerRowRegex.Matches(sectionHtml))
            {
                if (!int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var shirtNumber))
                {
                    continue;
                }

                var sortValue = match.Groups[2].Value;
                var title = match.Groups[3].Value;
                if (!sortValue.Contains(',', StringComparison.Ordinal))
                {
                    continue;
                }

                byNumber[shirtNumber] = title;
                entries.Add(new SquadEntry(shirtNumber, title, sortValue, PlayerNameMatcher.BuildKeysFromSortAndTitle(sortValue, title)));
            }

            if (entries.Count == 0)
            {
                continue;
            }

            index._titlesByCountryAndNumber[countrySlug] = byNumber;
            index._entriesByCountry[countrySlug] = entries;
        }

        return index;
    }
    private async Task SaveAsync(string cachePath, CancellationToken cancellationToken)
    {
        var cached = new CachedSquadIndex
        {
            Countries = _entriesByCountry.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.Select(entry => new CachedSquadPlayer
                {
                    ShirtNumber = entry.ShirtNumber,
                    WikipediaTitle = entry.WikipediaTitle,
                    SortValue = entry.SortValue
                }).ToList(),
                StringComparer.OrdinalIgnoreCase)
        };

        var directory = Path.GetDirectoryName(cachePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = File.Create(cachePath);
        await JsonSerializer.SerializeAsync(stream, cached, cancellationToken: cancellationToken).ConfigureAwait(false);
    }
    private static string GetCachePath(Championship championship)
    {
        var suffix = championship == Championship.Men ? "2018" : "2019";
        return WorldCupPaths.Resolve($"UserData/squad-wiki-index-{suffix}.json");
    }
    private static async Task<string?> FetchParsedPageHtmlAsync(string pageTitle, CancellationToken cancellationToken)
    {
        var url =
            "https://en.wikipedia.org/w/api.php?action=parse&format=json&prop=text&page=" +
            Uri.EscapeDataString(pageTitle);

        using var document = await RemotePlayerPhotoLookup.GetJsonDocumentAsync(url, cancellationToken).ConfigureAwait(false);
        if (!document.RootElement.TryGetProperty("parse", out var parse) ||
            !parse.TryGetProperty("text", out var text) ||
            !text.TryGetProperty("*", out var htmlElement))
        {
            return null;
        }

        return htmlElement.GetString();
    }
    private sealed record SquadEntry(int ShirtNumber, string WikipediaTitle, string SortValue, HashSet<string> MatchKeys);

    private sealed class CachedSquadIndex
    {
        public Dictionary<string, List<CachedSquadPlayer>> Countries { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }
    private sealed class CachedSquadPlayer
    {
        public int ShirtNumber { get; set; }
        public string SortValue { get; set; } = string.Empty;
        public string WikipediaTitle { get; set; } = string.Empty;
    }
}
internal static class PlayerNameMatcher
{
    public static HashSet<string> BuildKeys(string apiName)
    {
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        AddKeyVariants(keys, apiName.Trim());

        var parts = apiName.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
        {
            return keys;
        }

        var (given, family) = SplitFifaName(parts);
        if (!string.IsNullOrWhiteSpace(given) && !string.IsNullOrWhiteSpace(family))
        {
            AddKeyVariants(keys, $"{given} {family}");
            AddKeyVariants(keys, $"{family} {given}");
        }

        return keys;
    }
    public static HashSet<string> BuildKeysFromSortAndTitle(string sortValue, string wikipediaTitle)
    {
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        AddKeyVariants(keys, wikipediaTitle);

        var commaIndex = sortValue.IndexOf(',', StringComparison.Ordinal);
        if (commaIndex > 0 && commaIndex < sortValue.Length - 1)
        {
            var family = sortValue[..commaIndex].Trim();
            var given = sortValue[(commaIndex + 1)..].Trim();
            AddKeyVariants(keys, $"{given} {family}");
            AddKeyVariants(keys, $"{family} {given}");
        }

        return keys;
    }
    private static void AddKeyVariants(ISet<string> keys, string value)
    {
        var normalized = Normalize(value);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return;
        }

        keys.Add(normalized);
        keys.Add(Compact(normalized));

        var withoutHyphens = normalized.Replace("-", " ", StringComparison.Ordinal);
        keys.Add(withoutHyphens);
        keys.Add(Compact(withoutHyphens));

        var withHyphen = InsertHyphenBeforeFinalSyllable(normalized);
        if (!string.IsNullOrWhiteSpace(withHyphen))
        {
            keys.Add(withHyphen);
            keys.Add(Compact(withHyphen));
        }
    }
    private static (string Given, string Family) SplitFifaName(string[] parts)
    {
        if (parts.Length >= 2 &&
            IsFamilyNameToken(parts[0]) &&
            !IsFamilyNameToken(parts[1]))
        {
            return (
                ToTitleCase(string.Join(' ', parts.Skip(1))),
                ToTitleCase(parts[0]));
        }

        var familyStart = -1;
        for (var index = 0; index < parts.Length; index++)
        {
            if (IsFamilyNameToken(parts[index]))
            {
                familyStart = index;
                break;
            }
        }
        if (familyStart <= 0)
        {
            familyStart = Math.Min(1, parts.Length - 1);
        }
        return (
            ToTitleCase(string.Join(' ', parts.Take(familyStart))),
            ToTitleCase(string.Join(' ', parts.Skip(familyStart))));
    }
    private static bool IsFamilyNameToken(string word)
    {
        var letters = word.Where(char.IsLetter).ToArray();
        return letters.Length >= 2 && letters.All(char.IsUpper);
    }
    private static string Normalize(string value)
    {
        var collapsed = string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        var normalized = collapsed.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);
        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }
        return builder.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
    }
    private static string Compact(string value) =>
        new string(value.Where(char.IsLetterOrDigit).ToArray());
    private static string? InsertHyphenBeforeFinalSyllable(string normalizedValue)
    {
        var spaceIndex = normalizedValue.LastIndexOf(' ');
        if (spaceIndex < 0 || spaceIndex >= normalizedValue.Length - 4)
        {
            return null;
        }
        var given = normalizedValue[(spaceIndex + 1)..];
        if (given.Contains('-', StringComparison.Ordinal) || given.Length < 5)
        {
            return null;
        }
        var hyphenatedGiven = given[..^3] + "-" + given[^3..];
        return normalizedValue[..(spaceIndex + 1)] + hyphenatedGiven;
    }
    private static string ToTitleCase(string value) =>
        string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(word => word.Length switch
                {
                    0 => word,
                    1 => word.ToUpperInvariant(),
                    _ => char.ToUpper(word[0], CultureInfo.InvariantCulture) + word[1..].ToLowerInvariant()
                })
            );
    public static IReadOnlyList<string> GetSearchTerms(string apiName)
    {
        var keys = BuildKeys(apiName);
        return keys.Where(key => key.Any(char.IsWhiteSpace)).OrderByDescending(key => key.Length).Distinct(StringComparer.OrdinalIgnoreCase).Take(6).ToList();
    }
}
