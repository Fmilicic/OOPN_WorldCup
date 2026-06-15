using WorldCup.Data.Models;
using WorldCup.Data.Services;
using WorldCup.Wpf.Helpers;
namespace WorldCup.Wpf.ViewModels;

public sealed class PitchPlayerViewModel : ViewModelBase
{
    private readonly Action<PitchPlayerViewModel>? _onSelected;

    public PitchPlayerViewModel(
        Player player,
        string fifaCode,
        double x,
        double y,
        int formationRow,
        double visualScale,
        Action<PitchPlayerViewModel>? onSelected)
    {
        Player = player;
        FifaCode = fifaCode;
        X = x;
        Y = y;
        FormationRow = formationRow;
        VisualScale = visualScale;
        _onSelected = onSelected;
        SelectCommand = new RelayCommand(() => _onSelected?.Invoke(this));
    }
    public Player Player { get; }
    public string FifaCode { get; }
    public string Name => Player.Name;
    public string PitchDisplayName => ExtractPitchDisplayName(Player.Name);
    public int ShirtNumber => Player.ShirtNumber;
    public string Position => Player.Position;
    public bool IsCaptain => Player.IsCaptain;
    public string ImagePath => PlayerImageResolver.GetPlayerImagePath(FifaCode, ShirtNumber, Name);
    public void RefreshImage() => OnPropertyChanged(nameof(ImagePath));
    public double X { get; }
    public double Y { get; }
    public int FormationRow { get; }
    public int ZIndex => FormationRow;
    public double VisualScale { get; }
    public double MarkerWidth => PitchLayoutHelper.DesignMarkerWidth * VisualScale;
    public double MarkerHeight => PitchLayoutHelper.DesignMarkerHeight * VisualScale;
    public double ImageSize => 34 * VisualScale;
    public double NameFontSize => Math.Max(7, 8.5 * VisualScale);
    public double ContentWidth => 68 * VisualScale;
    public RelayCommand SelectCommand { get; }

    private static string ExtractPitchDisplayName(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
        {
            return fullName;
        }

        if (parts.Length == 1)
        {
            return parts[0];
        }

        var lastName = parts[^1].TrimStart('\'', '-');
        return string.IsNullOrEmpty(lastName) ? parts[^1] : lastName;
    }
}
