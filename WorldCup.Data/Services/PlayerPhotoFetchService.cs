using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using WorldCup.Data.Enums;
using WorldCup.Data.Models;
namespace WorldCup.Data.Services;

public sealed class PlayerPhotoFetchService
{
    private const int SavedImageSize = 128;
    private static readonly TimeSpan DelayBetweenPlayers = TimeSpan.FromMilliseconds(200);

    private readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    private readonly PlayerPhotoLookupCache _lookupCache = new();

    public PlayerPhotoFetchService()
    {
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "WorldCupStatistics/1.0 (university project; local photo fetch)");
    }
    public bool NeedsFetch(string fifaCode, int shirtNumber) =>
        !PlayerImageResolver.HasStoredPhoto(fifaCode, shirtNumber);

    public async Task<PlayerPhotoFetchResult> FetchPhotosAsync(
        IReadOnlyList<PlayerPhotoRequest> players,
        Championship championship,
        IProgress<PlayerPhotoFetchProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        await _lookupCache.LoadAsync().ConfigureAwait(false);
        var squadIndex = await WikipediaTournamentSquadIndex.LoadAsync(championship, cancellationToken).ConfigureAwait(false);

        var pending = PlayerPhotoRequestBuilder
            .Deduplicate(players)
            .Where(player => NeedsFetch(player.FifaCode, player.ShirtNumber))
            .ToList();

        var skipped = players.Count - pending.Count;
        var downloaded = 0;
        var notFound = 0;
        var failed = 0;
        var total = pending.Count;

        for (var index = 0; index < pending.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var player = pending[index];
            progress?.Report(new PlayerPhotoFetchProgress(index + 1, total, player.Name));

            try
            {
                var cacheKey = PlayerPhotoLookupCache.BuildKey(player.FifaCode, player.Name);
                string? imageUrl;
                if (_lookupCache.TryGet(cacheKey, out var cachedUrl))
                {
                    imageUrl = cachedUrl;
                }
                else
                {
                    imageUrl = await ResolveImageUrlAsync(player, squadIndex, cancellationToken).ConfigureAwait(false);
                    if (!string.IsNullOrWhiteSpace(imageUrl))
                    {
                        _lookupCache.Set(cacheKey, imageUrl);
                    }
                }

                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    notFound++;
                    continue;
                }

                if (await TryDownloadAndSaveAsync(player.FifaCode, player.ShirtNumber, imageUrl, cancellationToken)
                    .ConfigureAwait(false))
                {
                    downloaded++;
                }
                else
                {
                    failed++;
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                failed++;
            }

            if (index < pending.Count - 1)
            {
                await Task.Delay(DelayBetweenPlayers, cancellationToken).ConfigureAwait(false);
            }
        }

        await _lookupCache.SaveAsync().ConfigureAwait(false);

        return new PlayerPhotoFetchResult(
            players.Count,
            skipped,
            downloaded,
            notFound,
            failed);
    }
    private static async Task<string?> ResolveImageUrlAsync(
        PlayerPhotoRequest player,
        WikipediaTournamentSquadIndex? squadIndex,
        CancellationToken cancellationToken)
    {
        if (squadIndex is not null)
        {
            var wikipediaTitle = squadIndex.TryResolveWikipediaTitle(
                player.FifaCode,
                player.ShirtNumber,
                player.Name);
            if (!string.IsNullOrWhiteSpace(wikipediaTitle))
            {
                var squadImageUrl = await RemotePlayerPhotoLookup.ResolveWikipediaTitleImageAsync(
                    wikipediaTitle,
                    cancellationToken).ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(squadImageUrl))
                {
                    return squadImageUrl;
                }
            }
        }

        return await RemotePlayerPhotoLookup.ResolveImageUrlAsync(
            player.Name,
            player.FifaCode,
            cancellationToken).ConfigureAwait(false);
    }
    private async Task<bool> TryDownloadAndSaveAsync(
        string fifaCode,
        int shirtNumber,
        string imageUrl,
        CancellationToken cancellationToken)
    {
        var destination = PlayerImageResolver.GetPlayerImageFilePath(fifaCode, shirtNumber);
        if (File.Exists(destination))
        {
            return false;
        }

        var tempPath = destination + ".tmp";
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, imageUrl);
            request.Headers.Referrer = new Uri("https://en.wikipedia.org/");
            using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
            if (bytes.Length < 128)
            {
                return false;
            }

            using var input = new MemoryStream(bytes);
            using var source = Image.FromStream(input);
            using var resized = new Bitmap(SavedImageSize, SavedImageSize);
            using (var graphics = Graphics.FromImage(resized))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(source, 0, 0, SavedImageSize, SavedImageSize);
            }

            var directory = Path.GetDirectoryName(destination);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }

            resized.Save(tempPath, ImageFormat.Jpeg);

            if (File.Exists(destination))
            {
                File.Delete(destination);
            }

            File.Move(tempPath, destination);
            return true;
        }
        catch
        {
            if (File.Exists(tempPath))
            {
                try
                {
                    File.Delete(tempPath);
                }
                catch
                {
                }
            }

            if (File.Exists(destination) && !IsValidImageFile(destination))
            {
                try
                {
                    File.Delete(destination);
                }
                catch
                {
                }
            }
            return false;
        }
    }
    private static bool IsValidImageFile(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            using var image = Image.FromStream(stream);
            return image.Width > 0 && image.Height > 0;
        }
        catch
        {
            return false;
        }
    }
}
