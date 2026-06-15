#nullable disable
namespace WorldCup.WinForms.Forms;

partial class ConfirmDialog
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel _layout;
    private Label _messageLabel;
    private FlowLayoutPanel _buttonsPanel;
    private Button _yesButton;
    private Button _noButton;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _layout = new TableLayoutPanel();
        _messageLabel = new Label();
        _buttonsPanel = new FlowLayoutPanel();
        _yesButton = new Button();
        _noButton = new Button();
        SuspendLayout();

        _layout.ColumnCount = 1;
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _layout.Controls.Add(_messageLabel, 0, 0);
        _layout.Controls.Add(_buttonsPanel, 0, 1);
        _layout.Dock = DockStyle.Fill;
        _layout.Location = new Point(0, 0);
        _layout.Name = "_layout";
        _layout.Padding = new Padding(20);
        _layout.RowCount = 2;
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.Size = new Size(400, 120);
        _layout.TabIndex = 0;
        _layout.AutoSize = true;
        _layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;

        _messageLabel.AutoSize = true;
        _messageLabel.Location = new Point(23, 23);
        _messageLabel.Margin = new Padding(0, 0, 0, 16);
        _messageLabel.MaximumSize = new Size(360, 0);
        _messageLabel.Name = "_messageLabel";
        _messageLabel.Size = new Size(354, 15);
        _messageLabel.TabIndex = 0;
        _messageLabel.Text = "Message";
    
        _buttonsPanel.AutoSize = true;
        _buttonsPanel.Controls.Add(_yesButton);
        _buttonsPanel.Controls.Add(_noButton);
        _buttonsPanel.Dock = DockStyle.Fill;
        _buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
        _buttonsPanel.Location = new Point(23, 54);
        _buttonsPanel.Name = "_buttonsPanel";
        _buttonsPanel.Size = new Size(354, 30);
        _buttonsPanel.TabIndex = 1;
        _buttonsPanel.WrapContents = false;

        _yesButton.AutoSize = true;
        _yesButton.DialogResult = DialogResult.OK;
        _yesButton.Location = new Point(264, 0);
        _yesButton.Margin = new Padding(8, 0, 0, 0);
        _yesButton.MinimumSize = new Size(90, 30);
        _yesButton.Name = "_yesButton";
        _yesButton.Size = new Size(90, 30);
        _yesButton.TabIndex = 0;
        _yesButton.Text = "Yes";
        _yesButton.UseVisualStyleBackColor = true;
        
        _noButton.AutoSize = true;
        _noButton.DialogResult = DialogResult.Cancel;
        _noButton.Location = new Point(174, 0);
        _noButton.MinimumSize = new Size(90, 30);
        _noButton.Name = "_noButton";
        _noButton.Size = new Size(90, 30);
        _noButton.TabIndex = 1;
        _noButton.Text = "No";
        _noButton.UseVisualStyleBackColor = true;

        AcceptButton = _yesButton;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        CancelButton = _noButton;
        ClientSize = new Size(400, 120);
        Controls.Add(_layout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ConfirmDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Confirm";
        ResumeLayout(false);
        PerformLayout();
    }
}
