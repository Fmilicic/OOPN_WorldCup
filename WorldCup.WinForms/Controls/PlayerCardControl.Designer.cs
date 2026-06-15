#nullable disable
namespace WorldCup.WinForms.Controls;

partial class PlayerCardControl
{
    private System.ComponentModel.IContainer components = null;
    private PictureBox _pictureBox;
    private Label _nameLabel;
    private Label _numberLabel;
    private Label _positionLabel;
    private Label _captainLabel;
    private PictureBox _favoriteIcon;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _pictureBox.Image?.Dispose();
            _favoriteIcon.Image?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _pictureBox = new PictureBox();
        _nameLabel = new Label();
        _numberLabel = new Label();
        _positionLabel = new Label();
        _captainLabel = new Label();
        _favoriteIcon = new PictureBox();
        ((System.ComponentModel.ISupportInitialize)_pictureBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_favoriteIcon).BeginInit();
        SuspendLayout();

        _pictureBox.Cursor = Cursors.SizeAll;
        _pictureBox.Location = new Point(43, 8);
        _pictureBox.Name = "_pictureBox";
        _pictureBox.Size = new Size(64, 64);
        _pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        _pictureBox.TabIndex = 0;
        _pictureBox.TabStop = false;

        _nameLabel.Cursor = Cursors.SizeAll;
        _nameLabel.Font = new Font("Segoe UI", 8.25F);
        _nameLabel.Location = new Point(8, 78);
        _nameLabel.MaximumSize = new Size(134, 0);
        _nameLabel.Name = "_nameLabel";
        _nameLabel.Size = new Size(134, 15);
        _nameLabel.TabIndex = 1;
        _nameLabel.Text = "Player Name";
        _nameLabel.TextAlign = ContentAlignment.TopCenter;

        _numberLabel.AutoSize = true;
        _numberLabel.Cursor = Cursors.SizeAll;
        _numberLabel.Location = new Point(8, 112);
        _numberLabel.Name = "_numberLabel";
        _numberLabel.Size = new Size(22, 15);
        _numberLabel.TabIndex = 2;
        _numberLabel.Text = "#0";

        _positionLabel.AutoSize = true;
        _positionLabel.Cursor = Cursors.SizeAll;
        _positionLabel.Location = new Point(48, 112);
        _positionLabel.Name = "_positionLabel";
        _positionLabel.Size = new Size(50, 15);
        _positionLabel.TabIndex = 3;
        _positionLabel.Text = "Position";

        _captainLabel.AutoSize = true;
        _captainLabel.Cursor = Cursors.SizeAll;
        _captainLabel.Location = new Point(8, 134);
        _captainLabel.Name = "_captainLabel";
        _captainLabel.Size = new Size(0, 15);
        _captainLabel.TabIndex = 4;

        _favoriteIcon.BackColor = Color.Transparent;
        _favoriteIcon.Cursor = Cursors.SizeAll;
        _favoriteIcon.Location = new Point(124, 8);
        _favoriteIcon.Name = "_favoriteIcon";
        _favoriteIcon.Size = new Size(18, 18);
        _favoriteIcon.TabIndex = 5;
        _favoriteIcon.TabStop = false;

        AllowDrop = true;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(_favoriteIcon);
        Controls.Add(_captainLabel);
        Controls.Add(_positionLabel);
        Controls.Add(_numberLabel);
        Controls.Add(_nameLabel);
        Controls.Add(_pictureBox);
        Cursor = Cursors.SizeAll;
        Margin = new Padding(8);
        MinimumSize = new Size(150, 170);
        Name = "PlayerCardControl";
        Size = new Size(150, 170);
        ((System.ComponentModel.ISupportInitialize)_pictureBox).EndInit();
        ((System.ComponentModel.ISupportInitialize)_favoriteIcon).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
