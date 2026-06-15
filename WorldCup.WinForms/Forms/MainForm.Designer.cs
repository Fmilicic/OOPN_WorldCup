#nullable disable

namespace WorldCup.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel _headerPanel;
    private TableLayoutPanel _headerLayout;
    private Label _titleLabel;
    private Label _subtitleLabel;
    private MenuStrip _menuStrip;
    private ToolStripMenuItem _fileMenu;
    private ToolStripMenuItem _settingsMenuItem;
    private ToolStripMenuItem _downloadPhotosMenuItem;
    private ToolStripMenuItem _printPreviewMenuItem;
    private ToolStripMenuItem _printMenuItem;
    private ToolStripMenuItem _exitMenuItem;
    private ToolStripMenuItem _helpMenu;
    private ToolStripMenuItem _aboutMenuItem;
    private StatusStrip _statusStrip;
    private ToolStripStatusLabel _statusLabel;
    private ToolStripProgressBar _progressBar;
    private TableLayoutPanel _mainLayout;
    private GroupBox _teamGroup;
    private TableLayoutPanel _teamInner;
    private ComboBox _teamComboBox;
    private SplitContainer _playersSplit;
    private SplitContainer _playersContainer;
    private GroupBox _favoriteGroup;
    private FlowLayoutPanel _favoritePlayersPanel;
    private GroupBox _otherGroup;
    private FlowLayoutPanel _otherPlayersPanel;
    private TabControl _rankingsTabControl;
    private TabPage _goalsTabPage;
    private TabPage _yellowCardsTabPage;
    private TabPage _attendanceTabPage;
    private DataGridView _goalsGrid;
    private DataGridView _yellowCardsGrid;
    private DataGridView _attendanceGrid;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        _headerPanel = new Panel();
        _headerLayout = new TableLayoutPanel();
        _titleLabel = new Label();
        _subtitleLabel = new Label();
        _menuStrip = new MenuStrip();
        _fileMenu = new ToolStripMenuItem();
        _settingsMenuItem = new ToolStripMenuItem();
        _downloadPhotosMenuItem = new ToolStripMenuItem();
        _printPreviewMenuItem = new ToolStripMenuItem();
        _printMenuItem = new ToolStripMenuItem();
        _exitMenuItem = new ToolStripMenuItem();
        _helpMenu = new ToolStripMenuItem();
        _aboutMenuItem = new ToolStripMenuItem();
        _statusStrip = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel();
        _progressBar = new ToolStripProgressBar();
        _mainLayout = new TableLayoutPanel();
        _teamGroup = new GroupBox();
        _teamInner = new TableLayoutPanel();
        _teamComboBox = new ComboBox();
        _playersSplit = new SplitContainer();
        _playersContainer = new SplitContainer();
        _favoriteGroup = new GroupBox();
        _favoritePlayersPanel = new FlowLayoutPanel();
        _otherGroup = new GroupBox();
        _otherPlayersPanel = new FlowLayoutPanel();
        _rankingsTabControl = new TabControl();
        _goalsTabPage = new TabPage();
        _yellowCardsTabPage = new TabPage();
        _attendanceTabPage = new TabPage();
        _goalsGrid = new DataGridView();
        _yellowCardsGrid = new DataGridView();
        _attendanceGrid = new DataGridView();
        _headerPanel.SuspendLayout();
        _headerLayout.SuspendLayout();
        _menuStrip.SuspendLayout();
        _statusStrip.SuspendLayout();
        _mainLayout.SuspendLayout();
        _teamGroup.SuspendLayout();
        _teamInner.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_playersSplit).BeginInit();
        _playersSplit.Panel1.SuspendLayout();
        _playersSplit.Panel2.SuspendLayout();
        _playersSplit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_playersContainer).BeginInit();
        _playersContainer.Panel1.SuspendLayout();
        _playersContainer.Panel2.SuspendLayout();
        _playersContainer.SuspendLayout();
        _favoriteGroup.SuspendLayout();
        _otherGroup.SuspendLayout();
        _rankingsTabControl.SuspendLayout();
        _goalsTabPage.SuspendLayout();
        _yellowCardsTabPage.SuspendLayout();
        _attendanceTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_goalsGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_yellowCardsGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_attendanceGrid).BeginInit();
        SuspendLayout();

        _headerPanel.AutoSize = true;
        _headerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _headerPanel.BackColor = Color.FromArgb(15, 42, 34);
        _headerPanel.Controls.Add(_headerLayout);
        _headerPanel.Dock = DockStyle.Top;
        _headerPanel.Location = new Point(0, 24);
        _headerPanel.Name = "_headerPanel";
        _headerPanel.Size = new Size(1100, 70);
        _headerPanel.TabIndex = 3;

        _headerLayout.AutoSize = true;
        _headerLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _headerLayout.BackColor = Color.FromArgb(15, 42, 34);
        _headerLayout.ColumnCount = 1;
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _headerLayout.Controls.Add(_titleLabel, 0, 0);
        _headerLayout.Controls.Add(_subtitleLabel, 0, 1);
        _headerLayout.Dock = DockStyle.Top;
        _headerLayout.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
        _headerLayout.Location = new Point(0, 0);
        _headerLayout.Name = "_headerLayout";
        _headerLayout.Padding = new Padding(16, 10, 16, 10);
        _headerLayout.RowCount = 2;
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerLayout.Size = new Size(1100, 70);
        _headerLayout.TabIndex = 0;
        _headerLayout.Width = 800;

        _titleLabel.AutoSize = true;
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _titleLabel.ForeColor = Color.White;
        _titleLabel.Location = new Point(19, 13);
        _titleLabel.Margin = new Padding(0, 0, 0, 4);
        _titleLabel.Name = "_titleLabel";
        _titleLabel.Size = new Size(1062, 30);
        _titleLabel.TabIndex = 0;
        _titleLabel.Text = "World Cup";
 
        _subtitleLabel.AutoSize = true;
        _subtitleLabel.Dock = DockStyle.Fill;
        _subtitleLabel.Font = new Font("Segoe UI", 9F);
        _subtitleLabel.ForeColor = Color.FromArgb(210, 230, 220);
        _subtitleLabel.Location = new Point(19, 47);
        _subtitleLabel.Name = "_subtitleLabel";
        _subtitleLabel.Size = new Size(1062, 15);
        _subtitleLabel.TabIndex = 1;
        _subtitleLabel.Text = "Subtitle";

        _menuStrip.Items.AddRange(new ToolStripItem[] { _fileMenu, _helpMenu });
        _menuStrip.Location = new Point(0, 0);
        _menuStrip.Name = "_menuStrip";
        _menuStrip.Size = new Size(1100, 24);
        _menuStrip.TabIndex = 2;
        _fileMenu.DropDownItems.AddRange(new ToolStripItem[] {
            _settingsMenuItem,
            _downloadPhotosMenuItem,
            new ToolStripSeparator(),
            _printPreviewMenuItem,
            _printMenuItem,
            new ToolStripSeparator(),
            _exitMenuItem
        });
        _fileMenu.Name = "_fileMenu";
        _fileMenu.Size = new Size(37, 20);
        _fileMenu.Text = "File";

        _settingsMenuItem.Name = "_settingsMenuItem";
        _settingsMenuItem.Size = new Size(180, 22);
        _settingsMenuItem.Text = "Settings";

        _downloadPhotosMenuItem.Name = "_downloadPhotosMenuItem";
        _downloadPhotosMenuItem.Size = new Size(180, 22);
        _downloadPhotosMenuItem.Text = "Download Photos";

        _printPreviewMenuItem.Name = "_printPreviewMenuItem";
        _printPreviewMenuItem.Size = new Size(180, 22);
        _printPreviewMenuItem.Text = "Print Preview";

        _printMenuItem.Name = "_printMenuItem";
        _printMenuItem.Size = new Size(180, 22);
        _printMenuItem.Text = "Print";

        _exitMenuItem.Name = "_exitMenuItem";
        _exitMenuItem.Size = new Size(180, 22);
        _exitMenuItem.Text = "Exit";

        _helpMenu.DropDownItems.AddRange(new ToolStripItem[] { _aboutMenuItem });
        _helpMenu.Name = "_helpMenu";
        _helpMenu.Size = new Size(44, 20);
        _helpMenu.Text = "Help";

        _aboutMenuItem.Name = "_aboutMenuItem";
        _aboutMenuItem.Size = new Size(180, 22);
        _aboutMenuItem.Text = "About";

        _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, _progressBar });
        _statusStrip.Location = new Point(0, 728);
        _statusStrip.Name = "_statusStrip";
        _statusStrip.Size = new Size(1100, 22);
        _statusStrip.TabIndex = 1;

        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(968, 17);
        _statusLabel.Spring = true;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;

        _progressBar.Name = "_progressBar";
        _progressBar.Size = new Size(120, 16);
        _progressBar.Style = ProgressBarStyle.Marquee;
        _progressBar.Visible = false;

        _mainLayout.ColumnCount = 1;
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _mainLayout.Controls.Add(_teamGroup, 0, 0);
        _mainLayout.Controls.Add(_playersSplit, 0, 1);
        _mainLayout.Dock = DockStyle.Fill;
        _mainLayout.Location = new Point(0, 94);
        _mainLayout.Name = "_mainLayout";
        _mainLayout.Padding = new Padding(12);
        _mainLayout.RowCount = 2;
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _mainLayout.Size = new Size(1100, 634);
        _mainLayout.TabIndex = 0;

        _teamGroup.AutoSize = true;
        _teamGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _teamGroup.Controls.Add(_teamInner);
        _teamGroup.Dock = DockStyle.Top;
        _teamGroup.Location = new Point(15, 15);
        _teamGroup.Name = "_teamGroup";
        _teamGroup.Padding = new Padding(12, 20, 12, 12);
        _teamGroup.Size = new Size(1070, 72);
        _teamGroup.TabIndex = 0;
        _teamGroup.TabStop = false;
        _teamGroup.Text = "Favorite Team";

        _teamInner.AutoSize = true;
        _teamInner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _teamInner.ColumnCount = 1;
        _teamInner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _teamInner.Controls.Add(_teamComboBox, 0, 0);
        _teamInner.Dock = DockStyle.Top;
        _teamInner.Location = new Point(12, 36);
        _teamInner.Name = "_teamInner";
        _teamInner.RowCount = 1;
        _teamInner.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _teamInner.Size = new Size(1046, 32);
        _teamInner.TabIndex = 0;

        _teamComboBox.Dock = DockStyle.Top;
        _teamComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _teamComboBox.Location = new Point(3, 3);
        _teamComboBox.Margin = new Padding(0, 4, 0, 0);
        _teamComboBox.MinimumSize = new Size(200, 28);
        _teamComboBox.Name = "_teamComboBox";
        _teamComboBox.Size = new Size(1040, 28);
        _teamComboBox.TabIndex = 0;

        _playersSplit.Dock = DockStyle.Fill;
        _playersSplit.Location = new Point(15, 93);
        _playersSplit.Name = "_playersSplit";
        _playersSplit.Orientation = Orientation.Horizontal;
        _playersSplit.Panel1.Controls.Add(_playersContainer);
        _playersSplit.Panel2.Controls.Add(_rankingsTabControl);
        _playersSplit.Size = new Size(1070, 526);
        _playersSplit.SplitterDistance = 280;
        _playersSplit.TabIndex = 1;

        _playersContainer.Dock = DockStyle.Fill;
        _playersContainer.Location = new Point(0, 0);
        _playersContainer.Name = "_playersContainer";
        _playersContainer.Panel1.Controls.Add(_favoriteGroup);
        _playersContainer.Panel2.Controls.Add(_otherGroup);
        _playersContainer.Size = new Size(1070, 280);
        _playersContainer.SplitterDistance = 420;
        _playersContainer.TabIndex = 0;

        _favoriteGroup.Controls.Add(_favoritePlayersPanel);
        _favoriteGroup.Dock = DockStyle.Fill;
        _favoriteGroup.Location = new Point(0, 0);
        _favoriteGroup.Name = "_favoriteGroup";
        _favoriteGroup.Padding = new Padding(8);
        _favoriteGroup.Size = new Size(420, 280);
        _favoriteGroup.TabIndex = 0;
        _favoriteGroup.TabStop = false;
        _favoriteGroup.Text = "Favorite Players";

        _favoritePlayersPanel.AutoScroll = true;
        _favoritePlayersPanel.Dock = DockStyle.Fill;
        _favoritePlayersPanel.Location = new Point(8, 23);
        _favoritePlayersPanel.Name = "_favoritePlayersPanel";
        _favoritePlayersPanel.Size = new Size(404, 249);
        _favoritePlayersPanel.TabIndex = 0;
        _favoritePlayersPanel.WrapContents = true;

        _otherGroup.Controls.Add(_otherPlayersPanel);
        _otherGroup.Dock = DockStyle.Fill;
        _otherGroup.Location = new Point(0, 0);
        _otherGroup.Name = "_otherGroup";
        _otherGroup.Padding = new Padding(8);
        _otherGroup.Size = new Size(646, 280);
        _otherGroup.TabIndex = 0;
        _otherGroup.TabStop = false;
        _otherGroup.Text = "Other Players";

        _otherPlayersPanel.AutoScroll = true;
        _otherPlayersPanel.Dock = DockStyle.Fill;
        _otherPlayersPanel.Location = new Point(8, 23);
        _otherPlayersPanel.Name = "_otherPlayersPanel";
        _otherPlayersPanel.Size = new Size(630, 249);
        _otherPlayersPanel.TabIndex = 0;
        _otherPlayersPanel.WrapContents = true;

        _rankingsTabControl.Controls.Add(_goalsTabPage);
        _rankingsTabControl.Controls.Add(_yellowCardsTabPage);
        _rankingsTabControl.Controls.Add(_attendanceTabPage);
        _rankingsTabControl.Dock = DockStyle.Fill;
        _rankingsTabControl.Location = new Point(0, 0);
        _rankingsTabControl.Multiline = true;
        _rankingsTabControl.Name = "_rankingsTabControl";
        _rankingsTabControl.SelectedIndex = 0;
        _rankingsTabControl.Size = new Size(1070, 242);
        _rankingsTabControl.TabIndex = 0;

        _goalsTabPage.Controls.Add(_goalsGrid);
        _goalsTabPage.Location = new Point(4, 24);
        _goalsTabPage.Name = "_goalsTabPage";
        _goalsTabPage.Padding = new Padding(3);
        _goalsTabPage.Size = new Size(1062, 214);
        _goalsTabPage.TabIndex = 0;
        _goalsTabPage.Text = "Goals";
        _goalsTabPage.UseVisualStyleBackColor = true;

        _yellowCardsTabPage.Controls.Add(_yellowCardsGrid);
        _yellowCardsTabPage.Location = new Point(4, 24);
        _yellowCardsTabPage.Name = "_yellowCardsTabPage";
        _yellowCardsTabPage.Padding = new Padding(3);
        _yellowCardsTabPage.Size = new Size(1062, 214);
        _yellowCardsTabPage.TabIndex = 1;
        _yellowCardsTabPage.Text = "Yellow Cards";
        _yellowCardsTabPage.UseVisualStyleBackColor = true;

        _attendanceTabPage.Controls.Add(_attendanceGrid);
        _attendanceTabPage.Location = new Point(4, 24);
        _attendanceTabPage.Name = "_attendanceTabPage";
        _attendanceTabPage.Padding = new Padding(3);
        _attendanceTabPage.Size = new Size(1062, 214);
        _attendanceTabPage.TabIndex = 2;
        _attendanceTabPage.Text = "Attendance";
        _attendanceTabPage.UseVisualStyleBackColor = true;

        _goalsGrid.AllowUserToAddRows = false;
        _goalsGrid.AllowUserToDeleteRows = false;
        _goalsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _goalsGrid.BackgroundColor = Color.White;
        _goalsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _goalsGrid.Dock = DockStyle.Fill;
        _goalsGrid.Location = new Point(3, 3);
        _goalsGrid.Name = "_goalsGrid";
        _goalsGrid.ReadOnly = true;
        _goalsGrid.RowHeadersVisible = false;
        _goalsGrid.RowTemplate.Height = 56;
        _goalsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _goalsGrid.Size = new Size(1056, 208);
        _goalsGrid.TabIndex = 0;

        _yellowCardsGrid.AllowUserToAddRows = false;
        _yellowCardsGrid.AllowUserToDeleteRows = false;
        _yellowCardsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _yellowCardsGrid.BackgroundColor = Color.White;
        _yellowCardsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _yellowCardsGrid.Dock = DockStyle.Fill;
        _yellowCardsGrid.Location = new Point(3, 3);
        _yellowCardsGrid.Name = "_yellowCardsGrid";
        _yellowCardsGrid.ReadOnly = true;
        _yellowCardsGrid.RowHeadersVisible = false;
        _yellowCardsGrid.RowTemplate.Height = 56;
        _yellowCardsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _yellowCardsGrid.Size = new Size(1056, 208);
        _yellowCardsGrid.TabIndex = 0;

        _attendanceGrid.AllowUserToAddRows = false;
        _attendanceGrid.AllowUserToDeleteRows = false;
        _attendanceGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _attendanceGrid.BackgroundColor = Color.White;
        _attendanceGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _attendanceGrid.Dock = DockStyle.Fill;
        _attendanceGrid.Location = new Point(3, 3);
        _attendanceGrid.Name = "_attendanceGrid";
        _attendanceGrid.ReadOnly = true;
        _attendanceGrid.RowHeadersVisible = false;
        _attendanceGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _attendanceGrid.Size = new Size(1056, 208);
        _attendanceGrid.TabIndex = 0;

        BackColor = Color.FromArgb(244, 247, 246);
        ClientSize = new Size(1100, 750);
        Controls.Add(_mainLayout);
        Controls.Add(_statusStrip);
        Controls.Add(_menuStrip);
        Controls.Add(_headerPanel);
        KeyPreview = true;
        MainMenuStrip = _menuStrip;
        MinimumSize = new Size(1100, 750);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "World Cup";

        _headerPanel.ResumeLayout(false);
        _headerLayout.ResumeLayout(false);
        _headerLayout.PerformLayout();

        _menuStrip.ResumeLayout(false);
        _menuStrip.PerformLayout();

        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();

        _mainLayout.ResumeLayout(false);
        _mainLayout.PerformLayout();

        _teamGroup.ResumeLayout(false);
        _teamGroup.PerformLayout();
        _teamInner.ResumeLayout(false);

        _playersSplit.Panel1.ResumeLayout(false);
        _playersSplit.Panel2.ResumeLayout(false);

        ((System.ComponentModel.ISupportInitialize)_playersSplit).EndInit();
        _playersSplit.ResumeLayout(false);
        _playersContainer.Panel1.ResumeLayout(false);
        _playersContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_playersContainer).EndInit();
        _playersContainer.ResumeLayout(false);
        _favoriteGroup.ResumeLayout(false);
        _otherGroup.ResumeLayout(false);
        _rankingsTabControl.ResumeLayout(false);
        _goalsTabPage.ResumeLayout(false);
        _yellowCardsTabPage.ResumeLayout(false);
        _attendanceTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_goalsGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)_yellowCardsGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)_attendanceGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
