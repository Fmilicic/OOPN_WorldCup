using WorldCup.Data.Models;
using WorldCup.Wpf.ViewModels;
namespace WorldCup.Wpf.Helpers;

public static class PitchLayoutHelper
{
    public const double DesignMarkerWidth = 76;
    public const double DesignMarkerHeight = 76;
    private const int FormationRows = 4;
    private const double MinVisualScale = 0.52;

    private static readonly string[] OrderedPositions = ["Goalie", "Defender", "Midfield", "Forward"];

    public static (IReadOnlyList<PitchPlayerViewModel> Home, IReadOnlyList<PitchPlayerViewModel> Away) LayoutMatch(
        IEnumerable<Player> homePlayers,
        IEnumerable<Player> awayPlayers,
        string homeFifaCode,
        string awayFifaCode,
        double canvasWidth,
        double canvasHeight,
        Action<PitchPlayerViewModel>? onSelected)
    {
        var visualScale = ComputeVisualScale(canvasHeight);
        return (
            LayoutPlayers(homePlayers, homeFifaCode, canvasWidth, canvasHeight, isTopHalf: true, visualScale, onSelected),
            LayoutPlayers(awayPlayers, awayFifaCode, canvasWidth, canvasHeight, isTopHalf: false, visualScale, onSelected));
    }
    public static IReadOnlyList<PitchPlayerViewModel> LayoutPlayers(
        IEnumerable<Player> players,
        string fifaCode,
        double canvasWidth,
        double canvasHeight,
        bool isTopHalf,
        Action<PitchPlayerViewModel>? onSelected)
    {
        return LayoutPlayers(players, fifaCode, canvasWidth, canvasHeight, isTopHalf, ComputeVisualScale(canvasHeight), onSelected);
    }
    private static IReadOnlyList<PitchPlayerViewModel> LayoutPlayers(
        IEnumerable<Player> players,
        string fifaCode,
        double canvasWidth,
        double canvasHeight,
        bool isTopHalf,
        double visualScale,
        Action<PitchPlayerViewModel>? onSelected)
    {
        if (canvasWidth <= 0 || canvasHeight <= 0)
        {
            return [];
        }

        var grouped = players
            .GroupBy(player => NormalizePosition(player.Position))
            .ToDictionary(group => group.Key, group => group.OrderBy(player => player.ShirtNumber).ToList());

        var markerWidth = DesignMarkerWidth * visualScale;
        var markerHeight = DesignMarkerHeight * visualScale;
        var halfHeight = canvasHeight / 2;
        var markers = new List<PitchPlayerViewModel>();

        for (var rowIndex = 0; rowIndex < FormationRows; rowIndex++)
        {
            var position = OrderedPositions[rowIndex];
            if (!grouped.TryGetValue(position, out var rowPlayers))
            {
                continue;
            }

            var rowOffset = (rowIndex + 1) * (halfHeight / (FormationRows + 1));
            var centerY = isTopHalf ? rowOffset : canvasHeight - rowOffset;

            for (var columnIndex = 0; columnIndex < rowPlayers.Count; columnIndex++)
            {
                var centerX = canvasWidth * (columnIndex + 1) / (rowPlayers.Count + 1);
                var left = centerX - markerWidth / 2;
                var top = centerY - markerHeight / 2;

                markers.Add(new PitchPlayerViewModel(
                    rowPlayers[columnIndex],
                    fifaCode,
                    left,
                    top,
                    rowIndex,
                    visualScale,
                    onSelected));
            }
        }

        return markers;
    }
    public static double ComputeVisualScale(double canvasHeight)
    {
        if (canvasHeight <= 0)
        {
            return 1.0;
        }

        var halfHeight = canvasHeight / 2;
        var rowSpacing = halfHeight / (FormationRows + 1);
        var spacingScale = (rowSpacing - 4) / DesignMarkerHeight;

        var forwardCenterGap = canvasHeight - 2 * (4.0 / (FormationRows + 1)) * halfHeight;
        var midlineScale = (forwardCenterGap - 10) / DesignMarkerHeight;

        return Math.Clamp(Math.Min(1.0, Math.Min(spacingScale, midlineScale)), MinVisualScale, 1.0);
    }
    private static string NormalizePosition(string position) =>
        position switch
        {
            var value when value.Contains("Goal", StringComparison.OrdinalIgnoreCase) => "Goalie",
            var value when value.Contains("Def", StringComparison.OrdinalIgnoreCase) => "Defender",
            var value when value.Contains("Mid", StringComparison.OrdinalIgnoreCase) => "Midfield",
            _ => "Forward"
        };
}
