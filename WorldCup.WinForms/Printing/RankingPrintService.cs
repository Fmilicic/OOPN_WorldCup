using System.Drawing.Printing;
using WorldCup.Data.Models;
using WorldCup.WinForms.Helpers;
using WorldCup.WinForms.Properties;
namespace WorldCup.WinForms.Printing;

public enum RankingPrintMode
{
    Goals,
    YellowCards,
    Attendance
}
public sealed class RankingPrintService
{
    private const int ThumbnailSize = 32;
    private const int RowHeight = 36;
    private const int TextLeft = 48;

    private readonly RankingPrintMode _mode;
    private readonly string _title;
    private readonly IReadOnlyList<PlayerRankingEntry> _playerRankings;
    private readonly IReadOnlyList<AttendanceRankingEntry> _attendanceRankings;
    private int _currentIndex;

    public RankingPrintService(
        RankingPrintMode mode,
        string title,
        IReadOnlyList<PlayerRankingEntry> playerRankings,
        IReadOnlyList<AttendanceRankingEntry> attendanceRankings)
    {
        _mode = mode;
        _title = title;
        _playerRankings = OrderPlayers(playerRankings, mode);
        _attendanceRankings = attendanceRankings;
    }
    public void ShowPreview(IWin32Window owner)
    {
        using var document = CreateDocument();
        using var preview = new PrintPreviewDialog
        {
            Document = document,
            Width = 1000,
            Height = 700
        };
        preview.ShowDialog(owner);
    }
    public void Print(IWin32Window owner)
    {
        using var document = CreateDocument();
        using var dialog = new PrintDialog { Document = document, AllowSomePages = false };
        if (dialog.ShowDialog(owner) == DialogResult.OK)
        {
            document.Print();
        }
    }
    private PrintDocument CreateDocument()
    {
        _currentIndex = 0;
        var document = new PrintDocument();
        document.PrintPage += OnPrintPage;
        return document;
    }
    private void OnPrintPage(object? sender, PrintPageEventArgs args)
    {
        var graphics = args.Graphics ?? throw new InvalidOperationException("Print graphics are unavailable.");
        var bounds = args.MarginBounds;
        var y = bounds.Top;
        using var titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
        using var headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
        using var bodyFont = new Font("Segoe UI", 9);

        graphics.DrawString(_title, titleFont, Brushes.Black, bounds.Left, y);
        y += 40;

        if (_mode == RankingPrintMode.Attendance)
        {
            PrintAttendancePage(graphics, bounds, headerFont, bodyFont, ref y, args);
            return;
        }

        PrintPlayerPage(graphics, bounds, headerFont, bodyFont, ref y, args);
    }
    private void PrintPlayerPage(Graphics graphics, Rectangle bounds, Font headerFont, Font bodyFont, ref int y, PrintPageEventArgs args)
    {
        graphics.DrawString(Resources.Print_Picture, headerFont, Brushes.Black, bounds.Left, y);
        graphics.DrawString(Resources.Print_Player, headerFont, Brushes.Black, bounds.Left + TextLeft, y);
        graphics.DrawString(Resources.Print_Goals, headerFont, Brushes.Black, bounds.Left + 260, y);
        graphics.DrawString(Resources.Print_YellowCards, headerFont, Brushes.Black, bounds.Left + 330, y);
        graphics.DrawString(Resources.Print_Appearances, headerFont, Brushes.Black, bounds.Left + 450, y);
        y += 24;

        while (_currentIndex < _playerRankings.Count && y + RowHeight < bounds.Bottom)
        {
            var entry = _playerRankings[_currentIndex];
            var photo = ImageHelper.LoadPlayerImage(entry.FifaCode, entry.ShirtNumber, entry.Name);
            graphics.DrawImage(photo, bounds.Left, y, ThumbnailSize, ThumbnailSize);
            graphics.DrawString(entry.Name, bodyFont, Brushes.Black, bounds.Left + TextLeft, y + 8);
            graphics.DrawString(entry.Goals.ToString(), bodyFont, Brushes.Black, bounds.Left + 260, y + 8);
            graphics.DrawString(entry.YellowCards.ToString(), bodyFont, Brushes.Black, bounds.Left + 330, y + 8);
            graphics.DrawString(entry.Appearances.ToString(), bodyFont, Brushes.Black, bounds.Left + 450, y + 8);
            y += RowHeight;
            _currentIndex++;
        }

        args.HasMorePages = _currentIndex < _playerRankings.Count;
    }
    private void PrintAttendancePage(Graphics graphics, Rectangle bounds, Font headerFont, Font bodyFont, ref int y, PrintPageEventArgs args)
    {
        graphics.DrawString(Resources.Print_Location, headerFont, Brushes.Black, bounds.Left, y);
        graphics.DrawString(Resources.Print_Attendance, headerFont, Brushes.Black, bounds.Left + 220, y);
        graphics.DrawString(Resources.Print_Match, headerFont, Brushes.Black, bounds.Left + 320, y);
        y += 24;

        while (_currentIndex < _attendanceRankings.Count && y < bounds.Bottom - 20)
        {
            var entry = _attendanceRankings[_currentIndex];
            graphics.DrawString(entry.Location, bodyFont, Brushes.Black, bounds.Left, y);
            graphics.DrawString(entry.Attendance.ToString("N0", Thread.CurrentThread.CurrentCulture), bodyFont, Brushes.Black, bounds.Left + 220, y);
            graphics.DrawString($"{entry.HomeTeam} {entry.HomeGoals}:{entry.AwayGoals} {entry.AwayTeam}", bodyFont, Brushes.Black, bounds.Left + 320, y);
            y += 20;
            _currentIndex++;
        }

        args.HasMorePages = _currentIndex < _attendanceRankings.Count;
    }
    private static IReadOnlyList<PlayerRankingEntry> OrderPlayers(IReadOnlyList<PlayerRankingEntry> players, RankingPrintMode mode) =>
        mode == RankingPrintMode.YellowCards
            ? players.OrderByDescending(player => player.YellowCards).ThenByDescending(player => player.Goals).ToList()
            : players.OrderByDescending(player => player.Goals).ThenByDescending(player => player.YellowCards).ToList();
}
