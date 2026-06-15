using System.Globalization;
using WorldCup.Data;
using WorldCup.Data.Enums;
using WorldCup.Data.Exceptions;
using WorldCup.Data.Models;
using WorldCup.Data.Services;
using WorldCup.WinForms.Controls;
using WorldCup.WinForms.Helpers;
using WorldCup.WinForms.Printing;
using WorldCup.WinForms.Properties;
using WorldCup.WinForms.Services;
namespace WorldCup.WinForms.Forms;

public sealed partial class MainForm : Form
{
    private WorldCupService _service = null!;
    private ThemeService _themeService = null!;
    private UserSettings _settings = null!;

    private readonly HashSet<PlayerCardControl> _selectedCards = [];
    private IReadOnlyList<PlayerRankingEntry> _playerRankings = [];
    private IReadOnlyList<AttendanceRankingEntry> _attendanceRankings = [];
    private string _currentFifaCode = string.Empty;
    private bool _isLoading;
    private readonly HashSet<string> _photoDownloadHandledTeams = new(StringComparer.OrdinalIgnoreCase);
    private CancellationTokenSource? _photoFetchCts;

    public MainForm()
    {
        InitializeComponent();
    }
    public MainForm(WorldCupService service, ThemeService themeService, UserSettings settings) : this()
    {
        _service = service;
        _themeService = themeService;
        _settings = settings;

        ApplyTheme();
        ApplyLocalization();
        ConfigureGrids();
        WireEvents();
    }
    private void ApplyTheme()
    {
        Text = _themeService.Theme.Title;
        BackColor = _themeService.ContentBackground;
        _headerPanel.BackColor = _themeService.HeaderBackground;
        _headerLayout.BackColor = _themeService.HeaderBackground;
        _goalsGrid.BackgroundColor = _themeService.CardBackground;
        _yellowCardsGrid.BackgroundColor = _themeService.CardBackground;
        _attendanceGrid.BackgroundColor = _themeService.CardBackground;
    }
    private void WireEvents()
    {
        TextLayoutHelper.BindWrapWidth(_titleLabel, _headerLayout, 32);
        TextLayoutHelper.BindWrapWidth(_subtitleLabel, _headerLayout, 32);

        void SyncHeaderWidth()
        {
            _headerLayout.Width = ClientSize.Width;
        }

        Resize += (_, _) => SyncHeaderWidth();
        Load += (_, _) => SyncHeaderWidth();

        _settingsMenuItem.Click += (_, _) => OpenSettings();
        _downloadPhotosMenuItem.Click += async (_, _) => await DownloadCurrentTeamPhotosAsync();
        _printPreviewMenuItem.Click += (_, _) => PrintCurrentRanking(true);
        _printMenuItem.Click += (_, _) => PrintCurrentRanking(false);
        _exitMenuItem.Click += (_, _) => Close();
        _aboutMenuItem.Click += (_, _) =>
            MessageBox.Show(this, Resources.AppSubtitle, Resources.About, MessageBoxButtons.OK, MessageBoxIcon.Information);

        _teamComboBox.SelectedIndexChanged += async (_, _) => await OnTeamChangedAsync();

        _favoritePlayersPanel.Tag = true;
        _otherPlayersPanel.Tag = false;
        ConfigurePlayerPanel(_favoritePlayersPanel, true);
        ConfigurePlayerPanel(_otherPlayersPanel, false);

        FormClosing += OnFormClosing;
        FormClosed += (_, _) =>
        {
            _photoFetchCts?.Cancel();
            _photoFetchCts?.Dispose();
        };
        Shown += async (_, _) => await InitializeDataAsync();

        DragDropCoordinator.DropHandler = (card, toFavorites) => MoveCard(card, toFavorites);
    }
    private void ConfigureGrids()
    {
        ConfigureRankingGrid(_goalsGrid);
        ConfigureRankingGrid(_yellowCardsGrid);
        ConfigureAttendanceGrid(_attendanceGrid);
    }
    private void ConfigureRankingGrid(DataGridView grid)
    {
        var pictureColumn = new DataGridViewImageColumn
        {
            Name = ImageHelper.RankingPictureColumnName,
            HeaderText = Resources.ColumnPicture,
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            Width = 56,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            MinimumWidth = 56
        };
        grid.Columns.Add(pictureColumn);
        grid.Columns.Add("player", Resources.ColumnPlayer);
        grid.Columns.Add("goals", Resources.ColumnGoals);
        grid.Columns.Add("yellow", Resources.ColumnYellowCards);
        grid.Columns.Add("appearances", Resources.ColumnAppearances);
        grid.Columns["player"].FillWeight = 200;
    }
    private void ConfigureAttendanceGrid(DataGridView grid)
    {
        grid.Columns.Add("location", Resources.ColumnLocation);
        grid.Columns.Add("attendance", Resources.ColumnAttendance);
        grid.Columns.Add("match", Resources.ColumnMatch);
    }
    private void RefreshPlayerPanelMenus()
    {
        RefreshPlayerPanelMenu(_favoritePlayersPanel, true);
        RefreshPlayerPanelMenu(_otherPlayersPanel, false);
    }
    private void RefreshPlayerPanelMenu(FlowLayoutPanel panel, bool isFavorite)
    {
        var menu = new ContextMenuStrip();
        if (isFavorite)
        {
            menu.Items.Add(Resources.MoveSelectedToOthers, null, (_, _) => MoveSelectedCards(false));
            menu.Items.Add(Resources.RemoveFromFavorites, null, (_, _) => MoveSelectedCards(false));
        }
        else
        {
            menu.Items.Add(Resources.MoveSelectedToFavorites, null, (_, _) => MoveSelectedCards(true));
            menu.Items.Add(Resources.AddToFavorites, null, (_, _) => MoveSelectedCards(true));
        }

        panel.ContextMenuStrip = menu;
    }
    private void ConfigurePlayerPanel(FlowLayoutPanel panel, bool isFavorite)
    {
        panel.AllowDrop = true;
        panel.DragEnter += (_, e) => SetDragEffect(e);
        panel.DragOver += (_, e) => SetDragEffect(e);
        panel.DragDrop += (_, _) => DragDropCoordinator.CompleteDrop(panel);

        RefreshPlayerPanelMenu(panel, isFavorite);
    }
    private static void SetDragEffect(DragEventArgs e)
    {
        if (DragDropCoordinator.DraggedCard is not null && e.Data?.GetDataPresent(typeof(string)) == true)
        {
            e.Effect = DragDropEffects.Move;
        }
    }
    private async Task InitializeDataAsync()
    {
        await RunWithLoadingAsync(async () =>
        {
            var teams = await _service.GetTeamsAsync(_settings.Championship);
            var orderedTeams = teams.OrderBy(team => team.Country).ToList();
            _teamComboBox.BeginUpdate();
            _teamComboBox.Items.Clear();
            foreach (var team in orderedTeams)
            {
                _teamComboBox.Items.Add(team);
            }
            _teamComboBox.DisplayMember = nameof(TeamResult.DisplayName);
            _teamComboBox.EndUpdate();

            TeamResult? selectedTeam = null;
            if (_service.Preferences.TryLoadFavoriteTeam(out var savedCode))
            {
                selectedTeam = orderedTeams.FirstOrDefault(team =>
                    string.Equals(team.FifaCode, savedCode, StringComparison.OrdinalIgnoreCase));
            }

            selectedTeam ??= orderedTeams.FirstOrDefault();
            if (selectedTeam is null)
            {
                return;
            }

            _teamComboBox.SelectedIndex = orderedTeams.IndexOf(selectedTeam);
            await LoadTeamContentAsync(selectedTeam);
        });
    }
    private async Task OnTeamChangedAsync()
    {
        if (_teamComboBox.SelectedItem is not TeamResult team || _isLoading)
        {
            return;
        }

        _service.Preferences.SaveFavoriteTeam(team.FifaCode);
        await RunWithLoadingAsync(async () => await LoadTeamContentAsync(team));
    }
    private async Task LoadTeamContentAsync(TeamResult team)
    {
        _photoFetchCts?.Cancel();
        _currentFifaCode = team.FifaCode;
        var squad = await _service.GetSquadFromFirstMatchAsync(_settings.Championship, team.FifaCode);
        var favoriteKeys = _service.Preferences.LoadFavoritePlayers(team.FifaCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
        PopulatePlayerPanels(squad, favoriteKeys);
        _playerRankings = await _service.GetPlayerRankingsAsync(_settings.Championship, team.FifaCode);
        _attendanceRankings = await _service.GetAttendanceRankingsAsync(_settings.Championship, team.FifaCode);
        PopulateRankings();
        await PromptTeamPhotoDownloadAsync(squad, team);
    }
    private async Task PromptTeamPhotoDownloadAsync(IReadOnlyList<SquadPlayer> squad, TeamResult team)
    {
        if (_photoDownloadHandledTeams.Contains(team.FifaCode))
        {
            return;
        }

        var requests = PlayerPhotoRequestBuilder.FromSquad(squad);
        var missing = PlayerPhotoRequestBuilder.CountMissingPhotos(requests, _service.PlayerPhotos);
        if (missing == 0)
        {
            _photoDownloadHandledTeams.Add(team.FifaCode);
            return;
        }

        var message = string.Format(
            CultureInfo.CurrentCulture,
            Resources.DownloadTeamPhotosPrompt,
            team.DisplayName,
            missing);

        if (!ConfirmDialog.Ask(this, message, Resources.DownloadTeamPhotosTitle))
        {
            _photoDownloadHandledTeams.Add(team.FifaCode);
            return;
        }

        await RunTeamPhotoFetchAsync(requests);
        _photoDownloadHandledTeams.Add(team.FifaCode);
    }
    private async Task RunTeamPhotoFetchAsync(IReadOnlyList<PlayerPhotoRequest> requests)
    {
        _photoFetchCts?.Cancel();
        _photoFetchCts?.Dispose();
        _photoFetchCts = new CancellationTokenSource();
        var token = _photoFetchCts.Token;

        _progressBar.Visible = true;
        try
        {
            var progress = new Progress<PlayerPhotoFetchProgress>(update =>
            {
                _statusLabel.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    Resources.DownloadingPhotosProgress,
                    update.Current,
                    update.Total,
                    update.PlayerName);
            });

            var result = await _service.PlayerPhotos.FetchPhotosAsync(requests, _settings.Championship, progress, token);
            if (!IsDisposed)
            {
                RefreshAllPlayerPhotos();
            }
            _statusLabel.Text = string.Format(
                CultureInfo.CurrentCulture,
                Resources.DownloadPhotosComplete,
                result.Downloaded,
                result.NotFound + result.Failed);
        }
        catch (OperationCanceledException)
        {
            _statusLabel.Text = string.Empty;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                ex.Message,
                Resources.ErrorTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            _statusLabel.Text = string.Empty;
        }
        finally
        {
            _progressBar.Visible = false;
        }
    }
    private void RefreshAllPlayerPhotos()
    {
        if (InvokeRequired)
        {
            BeginInvoke(RefreshAllPlayerPhotos);
            return;
        }

        foreach (var card in _favoritePlayersPanel.Controls.OfType<PlayerCardControl>()
            .Concat(_otherPlayersPanel.Controls.OfType<PlayerCardControl>()))
        {
            card.RefreshPhoto();
        }

        PopulateRankings();
    }
    private async Task DownloadCurrentTeamPhotosAsync()
    {
        if (string.IsNullOrWhiteSpace(_currentFifaCode) || _teamComboBox.SelectedItem is not TeamResult team)
        {
            return;
        }

        var squad = await _service.GetSquadFromFirstMatchAsync(_settings.Championship, team.FifaCode);
        var requests = PlayerPhotoRequestBuilder.FromSquad(squad);
        var missing = PlayerPhotoRequestBuilder.CountMissingPhotos(requests, _service.PlayerPhotos);
        if (missing == 0)
        {
            MessageBox.Show(
                this,
                Resources.DownloadPhotosNoneMissing,
                Resources.DownloadTeamPhotosTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            RefreshAllPlayerPhotos();
            return;
        }

        await RunTeamPhotoFetchAsync(requests);
    }
    private void PopulatePlayerPanels(IReadOnlyList<SquadPlayer> squad, HashSet<string> favoriteKeys)
    {
        ClearPlayerPanels();
        foreach (var player in squad)
        {
            var isFavorite = favoriteKeys.Contains(player.Key);
            var card = CreatePlayerCard(player, isFavorite);
            (isFavorite ? _favoritePlayersPanel : _otherPlayersPanel).Controls.Add(card);
        }
    }
    private PlayerCardControl CreatePlayerCard(SquadPlayer player, bool isFavorite)
    {
        var card = new PlayerCardControl(player, isFavorite, _themeService.CardBackground, _themeService.AccentColor)
        {
            IsFavoritePanel = isFavorite
        };
        card.SelectionChanged += OnCardSelectionChanged;
        card.FavoriteToggleRequested += (_, _) => MoveCard(card, !card.IsFavoritePanel);
        return card;
    }
    private void OnCardSelectionChanged(object? sender, EventArgs e)
    {
        if (sender is not PlayerCardControl card)
        {
            return;
        }

        if ((ModifierKeys & Keys.Control) == Keys.Control)
        {
            if (_selectedCards.Contains(card))
            {
                _selectedCards.Remove(card);
                card.SetSelected(false, _themeService.AccentColor);
            }
            else
            {
                _selectedCards.Add(card);
                card.SetSelected(true, _themeService.AccentColor);
            }

            return;
        }

        foreach (var selected in _selectedCards)
        {
            selected.SetSelected(false, _themeService.AccentColor);
        }

        _selectedCards.Clear();
        _selectedCards.Add(card);
        card.SetSelected(true, _themeService.AccentColor);
    }
    private void MoveSelectedCards(bool toFavorites)
    {
        foreach (var card in _selectedCards.ToList())
        {
            if (toFavorites && !CanAddFavorite())
            {
                break;
            }

            MoveCard(card, toFavorites);
        }
    }
    private bool CanAddFavorite() =>
        _favoritePlayersPanel.Controls.OfType<PlayerCardControl>().Count() < PreferenceConstants.MaxFavoritePlayers;

    private void MoveCard(PlayerCardControl card, bool toFavorites)
    {
        if (card.IsFavoritePanel == toFavorites)
        {
            return;
        }

        if (toFavorites && !CanAddFavorite())
        {
            MessageBox.Show(
                this,
                Resources.MaxFavoritePlayers,
                Resources.FavoritePlayers,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        card.Parent?.Controls.Remove(card);
        var targetPanel = toFavorites ? _favoritePlayersPanel : _otherPlayersPanel;
        var insertIndex = toFavorites ? -1 : GetOtherPlayersInsertIndex(card.Player.ShirtNumber);
        targetPanel.Controls.Add(card);

        if (!toFavorites)
        {
            targetPanel.Controls.SetChildIndex(card, insertIndex);
        }

        card.SetFavoriteState(toFavorites, _themeService.AccentColor);
        SaveFavoritePlayers();
    }
    private int GetOtherPlayersInsertIndex(int shirtNumber)
    {
        var index = 0;
        foreach (var other in _otherPlayersPanel.Controls.OfType<PlayerCardControl>())
        {
            if (other.Player.ShirtNumber > shirtNumber)
            {
                break;
            }

            index++;
        }
        return index;
    }
    private void SaveFavoritePlayers()
    {
        var keys = _favoritePlayersPanel.Controls
            .OfType<PlayerCardControl>()
            .Select(card => card.Player.Key);
        if (string.IsNullOrWhiteSpace(_currentFifaCode))
        {
            return;
        }

        _service.Preferences.SaveFavoritePlayers(_currentFifaCode, keys);
    }
    private void ClearPlayerPanels()
    {
        foreach (var card in _favoritePlayersPanel.Controls.OfType<PlayerCardControl>().Concat(_otherPlayersPanel.Controls.OfType<PlayerCardControl>()))
        {
            card.Dispose();
        }

        _favoritePlayersPanel.Controls.Clear();
        _otherPlayersPanel.Controls.Clear();
        _selectedCards.Clear();
    }
    private void PopulateRankings()
    {
        PopulatePlayerGrid(_goalsGrid, _playerRankings.OrderByDescending(player => player.Goals).ThenByDescending(player => player.YellowCards));
        PopulatePlayerGrid(_yellowCardsGrid, _playerRankings.OrderByDescending(player => player.YellowCards).ThenByDescending(player => player.Goals));

        _attendanceGrid.Rows.Clear();
        foreach (var entry in _attendanceRankings)
        {
            _attendanceGrid.Rows.Add(
                entry.Location,
                entry.Attendance.ToString("N0", Thread.CurrentThread.CurrentCulture),
                $"{entry.HomeTeam} {entry.HomeGoals}:{entry.AwayGoals} {entry.AwayTeam}");
        }
    }
    private static void PopulatePlayerGrid(DataGridView grid, IEnumerable<PlayerRankingEntry> players)
    {
        ImageHelper.DisposeGridPhotos(grid);
        grid.Rows.Clear();
        foreach (var player in players)
        {
            var photo = ImageHelper.LoadPlayerImage(player.FifaCode, player.ShirtNumber, player.Name);
            grid.Rows.Add(photo, player.Name, player.Goals, player.YellowCards, player.Appearances);
        }
    }
    private void OpenSettings()
    {
        var updated = new SettingsForm(_settings).GetUpdatedSettings();
        if (updated is null)
        {
            return;
        }

        _service.Preferences.SaveUserSettings(updated);
        var championshipChanged = updated.Championship != _settings.Championship;
        var languageChanged = updated.Language != _settings.Language;
        _settings = updated;

        if (languageChanged)
        {
            CultureService.Apply(_settings.Language);
            ApplyLocalization();
        }

        if (championshipChanged)
        {
            _ = ReloadDataAsync();
        }
        else if (languageChanged)
        {
            PopulateRankings();
        }
    }
    private async Task ReloadDataAsync()
    {
        await InitializeDataAsync();
    }
    private void ApplyLocalization()
    {
        Text = _themeService.Theme.Title;
        _titleLabel.Text = _themeService.Theme.Title;
        _subtitleLabel.Text = string.IsNullOrWhiteSpace(_themeService.Theme.Subtitle)
            ? Resources.AppSubtitle
            : _themeService.Theme.Subtitle;

        _fileMenu.Text = Resources.File;
        _settingsMenuItem.Text = Resources.Settings;
        _downloadPhotosMenuItem.Text = Resources.DownloadTeamPhotosTitle;
        _printPreviewMenuItem.Text = Resources.PrintPreview;
        _printMenuItem.Text = Resources.Print;
        _exitMenuItem.Text = Resources.Exit;
        _helpMenu.Text = Resources.About;
        _aboutMenuItem.Text = Resources.About;

        _teamGroup.Text = Resources.FavoriteTeam;
        _favoriteGroup.Text = Resources.FavoritePlayers;
        _otherGroup.Text = Resources.OtherPlayers;

        if (_rankingsTabControl.TabPages.Count >= 3)
        {
            _goalsTabPage.Text = Resources.GoalsRanking;
            _yellowCardsTabPage.Text = Resources.YellowCardsRanking;
            _attendanceTabPage.Text = Resources.AttendanceRanking;
        }

        UpdateGridHeaders(_goalsGrid);
        UpdateGridHeaders(_yellowCardsGrid);
        UpdateAttendanceGridHeaders();

        RefreshPlayerPanelMenus();

        foreach (var card in _favoritePlayersPanel.Controls.OfType<PlayerCardControl>()
                     .Concat(_otherPlayersPanel.Controls.OfType<PlayerCardControl>()))
        {
            card.RefreshLocalization();
        }

        if (_isLoading)
        {
            _statusLabel.Text = Resources.Loading;
        }
    }
    private static void UpdateGridHeaders(DataGridView grid)
    {
        if (grid.Columns[ImageHelper.RankingPictureColumnName] is not null)
        {
            grid.Columns[ImageHelper.RankingPictureColumnName].HeaderText = Resources.ColumnPicture;
        }

        if (grid.Columns["player"] is not null)
        {
            grid.Columns["player"].HeaderText = Resources.ColumnPlayer;
        }

        if (grid.Columns["goals"] is not null)
        {
            grid.Columns["goals"].HeaderText = Resources.ColumnGoals;
        }

        if (grid.Columns["yellow"] is not null)
        {
            grid.Columns["yellow"].HeaderText = Resources.ColumnYellowCards;
        }

        if (grid.Columns["appearances"] is not null)
        {
            grid.Columns["appearances"].HeaderText = Resources.ColumnAppearances;
        }
    }
    private void UpdateAttendanceGridHeaders()
    {
        if (_attendanceGrid.Columns["location"] is not null)
        {
            _attendanceGrid.Columns["location"].HeaderText = Resources.ColumnLocation;
        }

        if (_attendanceGrid.Columns["attendance"] is not null)
        {
            _attendanceGrid.Columns["attendance"].HeaderText = Resources.ColumnAttendance;
        }

        if (_attendanceGrid.Columns["match"] is not null)
        {
            _attendanceGrid.Columns["match"].HeaderText = Resources.ColumnMatch;
        }
    }
    private void PrintCurrentRanking(bool preview)
    {
        var mode = _rankingsTabControl.SelectedIndex switch
        {
            1 => RankingPrintMode.YellowCards,
            2 => RankingPrintMode.Attendance,
            _ => RankingPrintMode.Goals
        };

        var title = _rankingsTabControl.SelectedTab?.Text ?? Resources.Rankings;
        var service = new RankingPrintService(mode, title, _playerRankings, _attendanceRankings);
        if (preview)
        {
            service.ShowPreview(this);
        }
        else
        {
            service.Print(this);
        }
    }
    private async Task RunWithLoadingAsync(Func<Task> action)
    {
        if (_isLoading)
        {
            return;
        }

        _isLoading = true;
        SetLoading(true);
        try
        {
            await action();
        }
        catch (WorldCupDataException ex)
        {
            MessageBox.Show(this, ex.Message, Resources.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception)
        {
            MessageBox.Show(this, Resources.UnexpectedError, Resources.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetLoading(false);
            _isLoading = false;
        }
    }
    private void SetLoading(bool isLoading)
    {
        _progressBar.Visible = isLoading;
        _statusLabel.Text = isLoading ? Resources.Loading : string.Empty;
        _teamComboBox.Enabled = !isLoading;
        UseWaitCursor = isLoading;
    }
    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            if (!ConfirmDialog.Ask(
                this,
                Resources.ConfirmExit,
                Resources.ConfirmExitTitle))
            {
                e.Cancel = true;
            }
        }
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter && ActiveControl is Button button)
        {
            button.PerformClick();
            return true;
        }

        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
