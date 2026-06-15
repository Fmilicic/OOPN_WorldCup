using WorldCup.Data.Models;
using WorldCup.WinForms.Helpers;
using WorldCup.WinForms.Properties;
namespace WorldCup.WinForms.Controls;

public sealed partial class PlayerCardControl : UserControl
{
    public SquadPlayer Player { get; private set; } = null!;
    private Color _cardBackground;

    private Point _dragStart;
    private bool _dragPending;
    private bool _isDragging;
    private bool _suppressClick;

    public bool IsFavoritePanel { get; set; }
    public bool IsCardSelected { get; private set; }

    public event EventHandler? SelectionChanged;
    public event EventHandler? FavoriteToggleRequested;

    public PlayerCardControl()
    {
        InitializeComponent();
    }
    public PlayerCardControl(SquadPlayer player, bool isFavorite, Color cardBackground, Color accentColor) : this()
    {
        BindPlayer(player, isFavorite, cardBackground, accentColor);
    }
    private void BindPlayer(SquadPlayer player, bool isFavorite, Color cardBackground, Color accentColor)
    {
        Player = player;
        IsFavoritePanel = isFavorite;
        _cardBackground = cardBackground;
        BackColor = cardBackground;

        _pictureBox.Image = ImageHelper.LoadPlayerImage(player.FifaCode, player.ShirtNumber, player.Name);
        _nameLabel.Text = player.Name;
        _numberLabel.Text = $"#{player.ShirtNumber}";
        _positionLabel.Text = player.Position;
        _captainLabel.ForeColor = accentColor;
        _captainLabel.Text = player.IsCaptain ? Resources.Captain : string.Empty;
        UpdateFavoriteIcon(isFavorite, accentColor);
        LayoutCard();

        var menu = new ContextMenuStrip();
        menu.Items.Add(Resources.AddToFavorites, null, (_, _) => FavoriteToggleRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(Resources.RemoveFromFavorites, null, (_, _) => FavoriteToggleRequested?.Invoke(this, EventArgs.Empty));
        ContextMenuStrip = menu;

        WireDragAndClick(this);
        foreach (Control control in Controls)
        {
            WireDragAndClick(control);
        }

        DragEnter += OnDragEnter;
        DragOver += OnDragOver;
        DragDrop += OnCardDragDrop;
    }
    public void RefreshPhoto()
    {
        var previous = _pictureBox.Image;
        _pictureBox.Image = ImageHelper.LoadPlayerImage(Player.FifaCode, Player.ShirtNumber, Player.Name);
        previous?.Dispose();
    }
    public void RefreshLocalization()
    {
        _captainLabel.Text = Player.IsCaptain ? Resources.Captain : string.Empty;
        ContextMenuStrip?.Items.Clear();
        if (ContextMenuStrip is not null)
        {
            ContextMenuStrip.Items.Add(Resources.AddToFavorites, null, (_, _) => FavoriteToggleRequested?.Invoke(this, EventArgs.Empty));
            ContextMenuStrip.Items.Add(Resources.RemoveFromFavorites, null, (_, _) => FavoriteToggleRequested?.Invoke(this, EventArgs.Empty));
        }
    }
    public void SetFavoriteState(bool isFavorite, Color accentColor)
    {
        IsFavoritePanel = isFavorite;
        UpdateFavoriteIcon(isFavorite, accentColor);
    }
    private void LayoutCard()
    {
        var nameHeight = _nameLabel.PreferredHeight;
        var detailsTop = 78 + nameHeight + 4;
        _numberLabel.Location = new Point(8, detailsTop);
        _positionLabel.Location = new Point(48, detailsTop);
        _captainLabel.Location = new Point(8, detailsTop + 22);
        Height = Math.Max(170, detailsTop + 52);
        MinimumSize = new Size(150, Height);
    }
    public void SetSelected(bool selected, Color accentColor)
    {
        IsCardSelected = selected;
        BackColor = selected ? Color.FromArgb(40, accentColor) : _cardBackground;
    }
    private void WireDragAndClick(Control control)
    {
        control.MouseDown += OnDragMouseDown;
        control.MouseUp += OnDragMouseUp;
        control.Click += (_, _) => HandleClick();
    }
    private void HandleClick()
    {
        if (_suppressClick || _isDragging)
        {
            return;
        }

        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }
    private void OnDragMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        _dragStart = PointToClient(Control.MousePosition);
        _dragPending = true;
        _suppressClick = false;
        Capture = true;
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        TryStartDrag();
    }
    private void TryStartDrag()
    {
        if (!_dragPending || !Capture || _isDragging)
        {
            return;
        }

        if ((Control.MouseButtons & MouseButtons.Left) == 0)
        {
            return;
        }

        var current = PointToClient(Control.MousePosition);
        var dragSize = SystemInformation.DragSize;
        if (Math.Abs(current.X - _dragStart.X) < dragSize.Width &&
            Math.Abs(current.Y - _dragStart.Y) < dragSize.Height)
        {
            return;
        }

        _dragPending = false;
        _isDragging = true;
        _suppressClick = true;
        Capture = false;
        DragDropCoordinator.DraggedCard = this;

        try
        {
            DoDragDrop(new DataObject(Player.Key), DragDropEffects.Move);
        }
        finally
        {
            _isDragging = false;
            if (DragDropCoordinator.DraggedCard == this)
            {
                DragDropCoordinator.DraggedCard = null;
            }
        }
    }
    private void OnDragMouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        _dragPending = false;
        Capture = false;
    }
    private void OnCardDragDrop(object? sender, DragEventArgs e)
    {
        if (Parent is FlowLayoutPanel panel)
        {
            DragDropCoordinator.CompleteDrop(panel);
        }
    }
    private static void OnDragEnter(object? sender, DragEventArgs e)
    {
        SetDragEffect(e);
    }
    private static void OnDragOver(object? sender, DragEventArgs e)
    {
        SetDragEffect(e);
    }
    private static void SetDragEffect(DragEventArgs e)
    {
        if (DragDropCoordinator.DraggedCard is not null && e.Data?.GetDataPresent(typeof(string)) == true)
        {
            e.Effect = DragDropEffects.Move;
        }
    }
    private void UpdateFavoriteIcon(bool isFavorite, Color accentColor)
    {
        _favoriteIcon.Image?.Dispose();
        _favoriteIcon.Image = CreateStarBitmap(isFavorite ? accentColor : Color.LightGray);
    }
    private static Bitmap CreateStarBitmap(Color color)
    {
        var bitmap = new Bitmap(18, 18);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(color);
        var points = new[]
        {
            new Point(9, 1),
            new Point(11, 7),
            new Point(17, 7),
            new Point(12, 11),
            new Point(14, 17),
            new Point(9, 13),
            new Point(4, 17),
            new Point(6, 11),
            new Point(1, 7),
            new Point(7, 7)
        };
        graphics.FillPolygon(brush, points);
        return bitmap;
    }
}
