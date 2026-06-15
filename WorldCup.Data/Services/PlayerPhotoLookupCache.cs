using System.Text.Json;
using WorldCup.Data.Exceptions;
namespace WorldCup.Data.Services;

internal sealed class PlayerPhotoLookupCache
{
    private static string CachePath => WorldCupPaths.Resolve("UserData/photo-lookup-cache.json");

    private readonly Dictionary<string, string?> _entries = new(StringComparer.OrdinalIgnoreCase);
    private bool _isDirty;

    public async Task LoadAsync()
    {
        _entries.Clear();
        if (!File.Exists(CachePath))
        {
            return;
        }

        try
        {
            await using var stream = File.OpenRead(CachePath);
            var loaded = await JsonSerializer.DeserializeAsync<Dictionary<string, string?>>(stream).ConfigureAwait(false);
            if (loaded is null)
            {
                return;
            }

            foreach (var (key, value) in loaded)
            {
                _entries[key] = value;
            }
        }
        catch
        {
        }
    }
    public bool TryGet(string cacheKey, out string? imageUrl)
    {
        if (_entries.TryGetValue(cacheKey, out imageUrl))
        {
            return true;
        }

        imageUrl = null;
        return false;
    }
    public void Set(string cacheKey, string? imageUrl)
    {
        _entries[cacheKey] = imageUrl;
        _isDirty = true;
    }
    public async Task SaveAsync()
    {
        if (!_isDirty)
        {
            return;
        }

        var directory = Path.GetDirectoryName(CachePath)
            ?? throw new WorldCupDataException("Photo lookup cache directory could not be resolved.");
        Directory.CreateDirectory(directory);

        await using var stream = File.Create(CachePath);
        await JsonSerializer.SerializeAsync(stream, _entries).ConfigureAwait(false);
        _isDirty = false;
    }
    public static string BuildKey(string fifaCode, string playerName) => $"v3|{fifaCode.ToUpperInvariant()}|{playerName.Trim()}";
}
