using WorldCup.WinForms.Properties;
namespace WorldCup.WinForms.Forms;

public sealed partial class ConfirmDialog : Form
{
    private ConfirmDialog()
    {
        InitializeComponent();
        _yesButton.Text = Resources.Yes;
        _noButton.Text = Resources.No;
        KeyDown += OnKeyDown;
    }
    private ConfirmDialog(string message, string title) : this()
    {
        Text = title;
        _messageLabel.Text = message;
    }
    public static bool Ask(IWin32Window? owner, string message, string title)
    {
        using var dialog = new ConfirmDialog(message, title);
        return dialog.ShowDialog(owner) == DialogResult.OK;
    }
    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
