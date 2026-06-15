using WorldCup.WinForms.Controls;
namespace WorldCup.WinForms.Helpers;

internal static class DragDropCoordinator
{
    public static PlayerCardControl? DraggedCard { get; set; }

    public static void CompleteDrop(FlowLayoutPanel panel)
    {
        if (DraggedCard is null) return;

        var toFavorites = panel.Tag is true;
        DropHandler?.Invoke(DraggedCard, toFavorites);
        DraggedCard = null;
    }
    public static Action<PlayerCardControl, bool>? DropHandler { get; set; }
}
