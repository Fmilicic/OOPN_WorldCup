#nullable disable

namespace WorldCup.WinForms.Controls;

partial class SettingsPanel
{
    private System.ComponentModel.IContainer components = null;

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
        _layout = new TableLayoutPanel();
        _championshipLabel = new Label();
        ChampionshipComboBox = new ComboBox();
        _languageLabel = new Label();
        LanguageComboBox = new ComboBox();
        _buttonPanel = new FlowLayoutPanel();
        AcceptButton = new Button();
        DismissButton = new Button();
        SuspendLayout();

        _layout.AutoSize = true;
        _layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _layout.ColumnCount = 2;
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        _layout.Controls.Add(_championshipLabel, 0, 0);
        _layout.Controls.Add(ChampionshipComboBox, 1, 0);
        _layout.Controls.Add(_languageLabel, 0, 1);
        _layout.Controls.Add(LanguageComboBox, 1, 1);
        _layout.Controls.Add(_buttonPanel, 1, 2);
        _layout.Dock = DockStyle.Fill;
        _layout.Location = new Point(0, 0);
        _layout.Name = "_layout";
        _layout.Padding = new Padding(16);
        _layout.RowCount = 3;
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.Size = new Size(408, 150);
        _layout.TabIndex = 0;

        _championshipLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _championshipLabel.AutoSize = true;
        _championshipLabel.Location = new Point(19, 19);
        _championshipLabel.Margin = new Padding(0, 8, 8, 8);
        _championshipLabel.Name = "_championshipLabel";
        _championshipLabel.Size = new Size(80, 15);
        _championshipLabel.TabIndex = 0;
        _championshipLabel.Text = "Championship";
        _championshipLabel.TextAlign = ContentAlignment.MiddleLeft;

        ChampionshipComboBox.Dock = DockStyle.Top;
        ChampionshipComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        ChampionshipComboBox.Location = new Point(171, 19);
        ChampionshipComboBox.Margin = new Padding(0, 8, 0, 8);
        ChampionshipComboBox.MinimumSize = new Size(220, 28);
        ChampionshipComboBox.Name = "ChampionshipComboBox";
        ChampionshipComboBox.Size = new Size(220, 28);
        ChampionshipComboBox.TabIndex = 1;

        _languageLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _languageLabel.AutoSize = true;
        _languageLabel.Location = new Point(19, 63);
        _languageLabel.Margin = new Padding(0, 8, 8, 8);
        _languageLabel.Name = "_languageLabel";
        _languageLabel.Size = new Size(59, 15);
        _languageLabel.TabIndex = 2;
        _languageLabel.Text = "Language";
        _languageLabel.TextAlign = ContentAlignment.MiddleLeft;

        LanguageComboBox.Dock = DockStyle.Top;
        LanguageComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        LanguageComboBox.Location = new Point(171, 63);
        LanguageComboBox.Margin = new Padding(0, 8, 0, 8);
        LanguageComboBox.MinimumSize = new Size(220, 28);
        LanguageComboBox.Name = "LanguageComboBox";
        LanguageComboBox.Size = new Size(220, 28);
        LanguageComboBox.TabIndex = 3;

        _buttonPanel.AutoSize = true;
        _buttonPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _buttonPanel.Controls.Add(AcceptButton);
        _buttonPanel.Controls.Add(DismissButton);
        _buttonPanel.Dock = DockStyle.Top;
        _buttonPanel.FlowDirection = FlowDirection.RightToLeft;
        _buttonPanel.Location = new Point(171, 107);
        _buttonPanel.Margin = new Padding(0, 12, 0, 0);
        _buttonPanel.Name = "_buttonPanel";
        _buttonPanel.Size = new Size(188, 30);
        _buttonPanel.TabIndex = 4;
        _buttonPanel.WrapContents = false;

        AcceptButton.Location = new Point(98, 0);
        AcceptButton.Name = "AcceptButton";
        AcceptButton.Size = new Size(90, 30);
        AcceptButton.TabIndex = 0;
        AcceptButton.Text = "OK";
        AcceptButton.UseVisualStyleBackColor = true;

        DismissButton.Location = new Point(2, 0);
        DismissButton.Name = "DismissButton";
        DismissButton.Size = new Size(90, 30);
        DismissButton.TabIndex = 1;
        DismissButton.Text = "Cancel";
        DismissButton.UseVisualStyleBackColor = true;

        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Controls.Add(_layout);
        MinimumSize = new Size(440, 0);
        Name = "SettingsPanel";
        Size = new Size(440, 150);
        ResumeLayout(false);
        PerformLayout();
    }

    private TableLayoutPanel _layout;
    private Label _championshipLabel;
    private Label _languageLabel;
    private FlowLayoutPanel _buttonPanel;
    public ComboBox ChampionshipComboBox;
    public ComboBox LanguageComboBox;
    public Button AcceptButton;
    public Button DismissButton;
}
