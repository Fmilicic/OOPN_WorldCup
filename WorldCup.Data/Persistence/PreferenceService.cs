using WorldCup.Data.Enums;
using WorldCup.Data.Exceptions;
using WorldCup.Data.Models;
namespace WorldCup.Data.Persistence;

public sealed class PreferenceService
{
    private static string SettingsPath => WorldCupPaths.Resolve("UserData/settings.txt");
    private static string FavoriteTeamPath => WorldCupPaths.Resolve("UserData/favorite-team.txt");
    private static string FavoritePlayersPath => WorldCupPaths.Resolve("UserData/favorite-players.txt");
    private static string WpfSettingsPath => WorldCupPaths.Resolve("UserData/wpf-settings.txt");

    public UserSettings LoadUserSettings()
    {
        if (!File.Exists(SettingsPath))
        {
            return new UserSettings { IsSet = false };
        }

        var lines = File.ReadAllLines(SettingsPath);
        if (lines.Length < 2)
        {
            return new UserSettings { IsSet = false };
        }

        return new UserSettings
        {
            Championship = ParseEnum(lines[0], Championship.Men),
            Language = ParseEnum(lines[1], AppLanguage.English),
            IsSet = true
        };
    }
    public void SaveUserSettings(UserSettings settings)
    {
        EnsureUserDataDirectory();
        File.WriteAllLines(SettingsPath,
        [
            settings.Championship.ToString(),
            settings.Language.ToString()
        ]);
        settings.IsSet = true;
    }
    public bool TryLoadFavoriteTeam(out string fifaCode)
    {
        fifaCode = string.Empty;
        if (!File.Exists(FavoriteTeamPath))
        {
            return false;
        }

        fifaCode = File.ReadAllText(FavoriteTeamPath).Trim();
        return !string.IsNullOrWhiteSpace(fifaCode);
    }
    public void SaveFavoriteTeam(string fifaCode)
    {
        EnsureUserDataDirectory();
        File.WriteAllText(FavoriteTeamPath, fifaCode.Trim().ToUpperInvariant());
    }
    public IReadOnlyList<string> LoadFavoritePlayers(string fifaCode)
    {
        var normalizedCode = fifaCode.Trim().ToUpperInvariant();
        return ReadAllFavoritePlayerEntries()
            .Where(entry => string.Equals(entry.FifaCode, normalizedCode, StringComparison.OrdinalIgnoreCase))
            .Select(entry => entry.PlayerKey)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(PreferenceConstants.MaxFavoritePlayers)
            .ToList();
    }
    public void SaveFavoritePlayers(string fifaCode, IEnumerable<string> playerKeys)
    {
        var normalizedCode = fifaCode.Trim().ToUpperInvariant();
        var entries = ReadAllFavoritePlayerEntries()
            .Where(entry => !string.Equals(entry.FifaCode, normalizedCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        entries.AddRange(playerKeys
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(PreferenceConstants.MaxFavoritePlayers)
            .Select(key => new FavoritePlayerEntry(normalizedCode, key))
         );

        WriteAllFavoritePlayerEntries(entries);
    }
    private IReadOnlyList<FavoritePlayerEntry> ReadAllFavoritePlayerEntries()
    {
        if (!File.Exists(FavoritePlayersPath))
        {
            return [];
        }

        var entries = new List<FavoritePlayerEntry>();
        var legacyLines = new List<string>();

        foreach (var line in File.ReadAllLines(FavoritePlayersPath))
        {
            var trimmed = line.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                continue;
            }

            var parts = trimmed.Split('|');
            if (parts.Length >= 3 && parts[0].Length == 3)
            {
                entries.Add(new FavoritePlayerEntry(
                    parts[0].ToUpperInvariant(),
                    $"{parts[1]}|{string.Join('|', parts.Skip(2))}"));
                continue;
            }

            if (parts.Length >= 2 && int.TryParse(parts[0], out _))
            {
                legacyLines.Add(trimmed);
            }
        }

        if (legacyLines.Count == 0)
        {
            return entries;
        }

        if (TryLoadFavoriteTeam(out var legacyTeam))
        {
            var normalizedLegacyTeam = legacyTeam.ToUpperInvariant();
            foreach (var legacyLine in legacyLines)
            {
                entries.Add(new FavoritePlayerEntry(normalizedLegacyTeam, legacyLine));
            }
        }

        WriteAllFavoritePlayerEntries(entries);
        return entries;
    }
    private void WriteAllFavoritePlayerEntries(IEnumerable<FavoritePlayerEntry> entries)
    {
        EnsureUserDataDirectory();
        File.WriteAllLines(
            FavoritePlayersPath,
            entries.Select(entry => $"{entry.FifaCode}|{entry.PlayerKey}"));
    }
    private sealed record FavoritePlayerEntry(string FifaCode, string PlayerKey);

    public WpfDisplaySettings LoadWpfSettings()
    {
        if (!File.Exists(WpfSettingsPath))
        {
            return new WpfDisplaySettings { IsSet = false };
        }

        var lines = File.ReadAllLines(WpfSettingsPath);
        if (lines.Length < 2)
        {
            return new WpfDisplaySettings { IsSet = false };
        }

        return new WpfDisplaySettings
        {
            Fullscreen = string.Equals(lines[0], "Fullscreen", StringComparison.OrdinalIgnoreCase),
            Resolution = lines[1].Trim(),
            IsSet = true
        };
    }
    public void SaveWpfSettings(bool fullscreen, string resolution)
    {
        EnsureUserDataDirectory();
        File.WriteAllLines(WpfSettingsPath,
        [
            fullscreen ? "Fullscreen" : "Windowed",
            resolution
        ]);
    }
    private static void EnsureUserDataDirectory()
    {
        var directory = Path.GetDirectoryName(SettingsPath)
            ?? throw new WorldCupDataException("User data directory could not be resolved.");
        Directory.CreateDirectory(directory);
    }
    private static TEnum ParseEnum<TEnum>(string value, TEnum fallback)
        where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(value, true, out var parsed) ? parsed : fallback;
}
