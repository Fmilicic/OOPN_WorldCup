#nullable disable
using WorldCup.WinForms.Controls;

namespace WorldCup.WinForms.Forms;

partial class InitialSettingsForm
{
    private System.ComponentModel.IContainer components = null;
    private SettingsPanel _settingsPanel;
    private ErrorProvider _errorProvider;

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
        components = new System.ComponentModel.Container();
        _settingsPanel = new SettingsPanel();
        _errorProvider = new ErrorProvider(components);
        SuspendLayout();

        _settingsPanel.Dock = DockStyle.Fill;
        _settingsPanel.Location = new Point(0, 0);
        _settingsPanel.Name = "_settingsPanel";
        _settingsPanel.Size = new Size(440, 150);
        _settingsPanel.TabIndex = 0;
        _settingsPanel.AcceptButton.DialogResult = DialogResult.OK;
        _settingsPanel.DismissButton.DialogResult = DialogResult.Cancel;

        _errorProvider.ContainerControl = this;

        AcceptButton = _settingsPanel.AcceptButton;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        CancelButton = _settingsPanel.DismissButton;
        ClientSize = new Size(440, 150);
        Controls.Add(_settingsPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(440, 0);
        Name = "InitialSettingsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Welcome — choose your preferences";
        ResumeLayout(false);
        PerformLayout();
    }
}
