using System.Collections.ObjectModel;
using System.Windows;
using WorldCup.Data.Enums;
using WorldCup.Data.Exceptions;
using WorldCup.Data.Models;
using WorldCup.Data.Services;
using WorldCup.Wpf.Helpers;
using WorldCup.Wpf.Resources;
using WorldCup.Wpf.Services;
using WorldCup.Wpf.Views;
namespace WorldCup.Wpf.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly WorldCupService _service;
    private readonly ThemeService _themeService;

    private UserSettings _settings;
    private TeamResult? _selectedTeam;
    private TeamResult? _selectedOpponent;
    private Match? _selectedMatch;
    private string _scoreText = "0 : 0";
    private string _statusText = string.Empty;
    private bool _isLoading;
    private CancellationTokenSource? _photoFetchCts;

    public MainViewModel(WorldCupService service, ThemeService themeService, UserSettings settings)
    {
        _service = service;
        _themeService = themeService;
        _settings = settings;

        Teams = [];
        Opponents = [];
        HomePlayers = [];
        AwayPlayers = [];

        OpenSettingsCommand = new RelayCommand(OpenSettings);
        DownloadPhotosCommand = new RelayCommand(() => _ = OpenDownloadPhotosAsync(), () => !IsFetchingPhotos && !IsLoading);
        ShowFavoriteTeamInfoCommand = new RelayCommand(() => ShowTeamInfo(SelectedTeam), () => SelectedTeam is not null);
        ShowOpponentTeamInfoCommand = new RelayCommand(() => ShowTeamInfo(SelectedOpponent), () => SelectedOpponent is not null);
    }
    public ObservableCollection<TeamResult> Teams { get; }
    public ObservableCollection<TeamResult> Opponents { get; }
    public ObservableCollection<PitchPlayerViewModel> HomePlayers { get; }
    public ObservableCollection<PitchPlayerViewModel> AwayPlayers { get; }

    public string Title => _themeService.Theme.Title;
    public string Subtitle => string.IsNullOrWhiteSpace(_themeService.Theme.Subtitle)
        ? LocalizedStrings.Get("AppSubtitle")
        : _themeService.Theme.Subtitle;

    public TeamResult? SelectedTeam
    {
        get => _selectedTeam;
        set
        {
            if (!SetProperty(ref _selectedTeam, value))
            {
                return;
            }

            if (IsLoading)
            {
                return;
            }

            _ = LoadOpponentsAsync();
        }
    }
    public TeamResult? SelectedOpponent
    {
        get => _selectedOpponent;
        set
        {
            if (!SetProperty(ref _selectedOpponent, value))
            {
                return;
            }

            UpdateSelectedMatch();
        }
    }
    public string ScoreText
    {
        get => _scoreText;
        private set => SetProperty(ref _scoreText, value);
    }
    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }
    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                OnPropertyChanged(nameof(ShowProgress));
            }
        }
    }
    public bool IsFetchingPhotos
    {
        get => _isFetchingPhotos;
        private set
        {
            if (SetProperty(ref _isFetchingPhotos, value))
            {
                OnPropertyChanged(nameof(ShowProgress));
                DownloadPhotosCommand.RaiseCanExecuteChanged();
            }
        }
    }
    private bool _isFetchingPhotos;

    public bool ShowProgress => IsLoading || IsFetchingPhotos;

    public RelayCommand OpenSettingsCommand { get; }
    public RelayCommand DownloadPhotosCommand { get; }
    public RelayCommand ShowFavoriteTeamInfoCommand { get; }
    public RelayCommand ShowOpponentTeamInfoCommand { get; }

    public async Task InitializeAsync()
    {
        await RunAsync(InitializeTeamsAndMatchAsync);
    }
    private async Task InitializeTeamsAndMatchAsync()
    {
        var teams = await _service.GetTeamsAsync(_settings.Championship);
        Teams.Clear();
        foreach (var team in teams.OrderBy(team => team.Country))
        {
            Teams.Add(team);
        }

        await ApplyTeamSelectionAsync(ResolveFavoriteTeam(), saveFavorite: false);
    }
    private TeamResult? ResolveFavoriteTeam()
    {
        if (_service.Preferences.TryLoadFavoriteTeam(out var favoriteCode))
        {
            var favorite = Teams.FirstOrDefault(team => string.Equals(team.FifaCode, favoriteCode, StringComparison.OrdinalIgnoreCase));
            if (favorite is not null)
            {
                return favorite;
            }
        }

        return Teams.FirstOrDefault();
    }
    private async Task ApplyTeamSelectionAsync(TeamResult? team, bool saveFavorite)
    {
        _photoFetchCts?.Cancel();

        if (team is null)
        {
            _selectedTeam = null;
            OnPropertyChanged(nameof(SelectedTeam));
            Opponents.Clear();
            _selectedOpponent = null;
            OnPropertyChanged(nameof(SelectedOpponent));
            await LoadSelectedMatchAsync();
            return;
        }

        _selectedTeam = team;
        OnPropertyChanged(nameof(SelectedTeam));

        if (saveFavorite)
        {
            _service.Preferences.SaveFavoriteTeam(team.FifaCode);
        }

        var opponents = await _service.GetOpponentsAsync(_settings.Championship, team.FifaCode);
        Opponents.Clear();
        foreach (var opponent in opponents)
        {
            Opponents.Add(opponent);
        }

        _selectedOpponent = Opponents.FirstOrDefault();
        OnPropertyChanged(nameof(SelectedOpponent));
        await LoadSelectedMatchAsync();
    }
    private async Task LoadSelectedMatchAsync()
    {
        if (SelectedTeam is null || SelectedOpponent is null)
        {
            _selectedMatch = null;
            ScoreText = "- : -";
            HomePlayers.Clear();
            AwayPlayers.Clear();
            OnPropertyChanged(nameof(SelectedMatchReady));
            return;
        }

        var matches = await _service.GetMatchesByCountryAsync(_settings.Championship, SelectedTeam.FifaCode);
        _selectedMatch = matches.FirstOrDefault(match =>
            match.InvolvesTeam(SelectedOpponent.FifaCode));

        if (_selectedMatch is null)
        {
            ScoreText = "- : -";
            HomePlayers.Clear();
            AwayPlayers.Clear();
            OnPropertyChanged(nameof(SelectedMatchReady));
            return;
        }

        ScoreText = $"{_selectedMatch.GetGoalsForTeam(SelectedTeam.FifaCode)} : {_selectedMatch.GetGoalsForTeam(SelectedOpponent.FifaCode)}";
        OnPropertyChanged(nameof(SelectedMatchReady));
        MatchChanged?.Invoke(this, EventArgs.Empty);
    }
    private async Task OpenDownloadPhotosAsync()
    {
        if (SelectedTeam is null)
        {
            return;
        }

        var options = await BuildDownloadOptionsAsync();
        if (options.All(option => !option.IsEnabled))
        {
            MessageBox.Show(
                LocalizedStrings.Get("DownloadPhotosNoneMissing"),
                LocalizedStrings.Get("DownloadPhotosTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        var window = new PhotoDownloadWindow(options)
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() != true || window.SelectedScope is null)
        {
            return;
        }

        await RunPhotoDownloadAsync(window.SelectedScope.Value);
    }
    private async Task<IReadOnlyList<PhotoDownloadOption>> BuildDownloadOptionsAsync()
    {
        var options = new List<PhotoDownloadOption>();

        if (SelectedTeam is not null)
        {
            var squad = await _service.GetSquadFromFirstMatchAsync(_settings.Championship, SelectedTeam.FifaCode);
            var requests = PlayerPhotoRequestBuilder.FromSquad(squad);
            var missing = PlayerPhotoRequestBuilder.CountMissingPhotos(requests, _service.PlayerPhotos);
            options.Add(new PhotoDownloadOption(PlayerPhotoDownloadScope.FavoriteTeam, string.Format(LocalizedStrings.Get("DownloadScopeFavorite"), SelectedTeam.DisplayName), missing, missing > 0));
        }

        if (SelectedOpponent is not null)
        {
            var squad = await _service.GetSquadFromFirstMatchAsync(_settings.Championship, SelectedOpponent.FifaCode);
            var requests = PlayerPhotoRequestBuilder.FromSquad(squad);
            var missing = PlayerPhotoRequestBuilder.CountMissingPhotos(requests, _service.PlayerPhotos);
            options.Add(new PhotoDownloadOption(PlayerPhotoDownloadScope.OpponentTeam, string.Format(LocalizedStrings.Get("DownloadScopeOpponent"), SelectedOpponent.DisplayName), missing, missing > 0));
        }

        if (_selectedMatch is not null && SelectedTeam is not null && SelectedOpponent is not null)
        {
            var requests = PlayerPhotoRequestBuilder.FromMatchStartingEleven(
                _selectedMatch,
                SelectedTeam.FifaCode,
                SelectedOpponent.FifaCode);
            var missing = PlayerPhotoRequestBuilder.CountMissingPhotos(requests, _service.PlayerPhotos);
            options.Add(new PhotoDownloadOption(
                PlayerPhotoDownloadScope.CurrentMatch,
                string.Format(
                    LocalizedStrings.Get("DownloadScopeMatch"),
                    SelectedTeam.DisplayName,
                    SelectedOpponent.DisplayName),
                missing,
                missing > 0));
        }

        return options;
    }
    private async Task RunPhotoDownloadAsync(PlayerPhotoDownloadScope scope)
    {
        var requests = await ResolvePhotoRequestsAsync(scope);
        if (requests.Count == 0)
        {
            return;
        }

        _photoFetchCts?.Cancel();
        _photoFetchCts?.Dispose();
        _photoFetchCts = new CancellationTokenSource();
        var token = _photoFetchCts.Token;

        IsFetchingPhotos = true;
        try
        {
            var progress = new Progress<PlayerPhotoFetchProgress>(update =>
            {
                StatusText = string.Format(
                    LocalizedStrings.Get("DownloadingPhotosProgress"),
                    update.Current,
                    update.Total,
                    update.PlayerName);
            });

            var result = await _service.PlayerPhotos.FetchPhotosAsync(requests, _settings.Championship, progress, token);
            RefreshAllPitchPhotos();
            StatusText = string.Format(LocalizedStrings.Get("DownloadPhotosComplete"), result.Downloaded, result.NotFound + result.Failed);
        }
        catch (OperationCanceledException)
        {
            StatusText = string.Empty;
        }
        catch (Exception)
        {
            MessageBox.Show(
                LocalizedStrings.Get("DownloadPhotosFailed"),
                LocalizedStrings.Get("ErrorTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            StatusText = string.Empty;
        }
        finally
        {
            IsFetchingPhotos = false;
        }
    }
    private async Task<IReadOnlyList<PlayerPhotoRequest>> ResolvePhotoRequestsAsync(PlayerPhotoDownloadScope scope)
    {
        switch (scope)
        {
            case PlayerPhotoDownloadScope.FavoriteTeam when SelectedTeam is not null:
                return PlayerPhotoRequestBuilder.FromSquad(
                    await _service.GetSquadFromFirstMatchAsync(_settings.Championship, SelectedTeam.FifaCode));
            case PlayerPhotoDownloadScope.OpponentTeam when SelectedOpponent is not null:
                return PlayerPhotoRequestBuilder.FromSquad(
                    await _service.GetSquadFromFirstMatchAsync(_settings.Championship, SelectedOpponent.FifaCode));
            case PlayerPhotoDownloadScope.CurrentMatch
                when _selectedMatch is not null && SelectedTeam is not null && SelectedOpponent is not null:
                return PlayerPhotoRequestBuilder.FromMatchStartingEleven(
                    _selectedMatch,
                    SelectedTeam.FifaCode,
                    SelectedOpponent.FifaCode);
            default:
                return [];
        }
    }
    private void RefreshAllPitchPhotos()
    {
        foreach (var marker in HomePlayers.Concat(AwayPlayers))
        {
            marker.RefreshImage();
        }
    }
    public void UpdatePitchLayout(double width, double height)
    {
        if (_selectedMatch is null || SelectedTeam is null || SelectedOpponent is null || width <= 0 || height <= 0)
        {
            return;
        }

        var favoriteStats = _selectedMatch.GetStatisticsForTeam(SelectedTeam.FifaCode);
        var opponentStats = _selectedMatch.GetStatisticsForTeam(SelectedOpponent.FifaCode);
        if (favoriteStats is null || opponentStats is null)
        {
            return;
        }

        HomePlayers.Clear();
        AwayPlayers.Clear();

        var (favoriteMarkers, opponentMarkers) = PitchLayoutHelper.LayoutMatch(
            favoriteStats.StartingEleven,
            opponentStats.StartingEleven,
            SelectedTeam.FifaCode,
            SelectedOpponent.FifaCode,
            width,
            height,
            OnPlayerSelected);

        foreach (var marker in favoriteMarkers)
        {
            HomePlayers.Add(marker);
        }

        foreach (var marker in opponentMarkers)
        {
            AwayPlayers.Add(marker);
        }
    }
    public void RefreshLocalization()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Subtitle));
    }
    private async Task LoadOpponentsAsync()
    {
        if (SelectedTeam is null)
        {
            return;
        }

        await RunAsync(() => ApplyTeamSelectionAsync(SelectedTeam, saveFavorite: true));
    }
    private void UpdateSelectedMatch()
    {
        if (IsLoading)
        {
            return;
        }

        _ = RunAsync(LoadSelectedMatchAsync);
    }
    public event EventHandler? MatchChanged;

    public bool SelectedMatchReady => _selectedMatch is not null;

    private void OnPlayerSelected(PitchPlayerViewModel player)
    {
        if (_selectedMatch is null)
        {
            return;
        }

        var stats = WorldCupService.BuildPlayerMatchStats(_selectedMatch, player.FifaCode, player.Player);
        var window = new PlayerDetailsWindow(new PlayerDetailsViewModel(stats));
        window.Owner = Application.Current.MainWindow;
        window.ShowDialog();
    }
    private void ShowTeamInfo(TeamResult? team)
    {
        if (team is null)
        {
            return;
        }

        var window = new TeamDetailsWindow(new TeamDetailsViewModel(team));
        window.Owner = Application.Current.MainWindow;
        window.ShowDialog();
    }
    private void OpenSettings()
    {
        var window = new SettingsWindow(_service, _settings, _service.Preferences.LoadWpfSettings());
        window.Owner = Application.Current.MainWindow;
        if (window.ShowDialog() == true && window.UpdatedSettings is not null)
        {
            var championshipChanged = window.UpdatedSettings.Championship != _settings.Championship;
            var languageChanged = window.UpdatedSettings.Language != _settings.Language;
            _settings = window.UpdatedSettings;
            _service.Preferences.SaveUserSettings(_settings);
            CultureService.Apply(_settings.Language);

            if (languageChanged)
            {
                LanguageResourceService.Apply(_settings.Language);
                RefreshLocalization();
            }

            if (championshipChanged || languageChanged)
            {
                _ = InitializeAsync();
            }

            if (languageChanged && _selectedMatch is not null)
            {
                MatchChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        if (window.UpdatedWpfSettings is not null)
        {
            ApplyWindowSettings(Application.Current.MainWindow!, window.UpdatedWpfSettings);
        }
    }
    public static void ApplyWindowSettings(Window window, WpfDisplaySettings settings)
    {
        if (settings.Fullscreen)
        {
            window.WindowState = WindowState.Maximized;
            window.WindowStyle = WindowStyle.None;
            window.ResizeMode = ResizeMode.NoResize;
            return;
        }

        window.WindowStyle = WindowStyle.SingleBorderWindow;
        window.ResizeMode = ResizeMode.CanResize;
        window.WindowState = WindowState.Normal;
        var (width, height) = settings.ParseResolution();
        window.Width = width;
        window.Height = height;
    }
    private async Task RunAsync(Func<Task> action)
    {
        if (IsLoading)
        {
            return;
        }

        IsLoading = true;
        StatusText = LocalizedStrings.Get("Loading");
        try
        {
            await action();
        }
        catch (WorldCupDataException ex)
        {
            MessageBox.Show(ex.Message, LocalizedStrings.Get("ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception)
        {
            MessageBox.Show(LocalizedStrings.Get("UnexpectedError"), LocalizedStrings.Get("ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsLoading = false;
            StatusText = string.Empty;
        }
    }
}
