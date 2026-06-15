namespace WorldCup.Data.Models;

public sealed record PlayerPhotoFetchProgress(int Current, int Total, string PlayerName);

public sealed record PlayerPhotoFetchResult(int Total, int Skipped, int Downloaded, int NotFound, int Failed);
