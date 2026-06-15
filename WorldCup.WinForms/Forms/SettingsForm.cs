using System.ComponentModel;
using WorldCup.Data.Models;
using WorldCup.WinForms.Properties;
namespace WorldCup.WinForms.Forms;

public sealed partial class SettingsForm : Form
{
    public SettingsForm() : this(null)
    {
    }
    public SettingsForm(UserSettings? current)
    {
        InitializeComponent();
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            ConfigureRuntime(current);
        }
    }
    private void ConfigureRuntime(UserSettings? current)
    {
        Text = Resources.Settings;
        _settingsPanel.ApplyLocalization();
        if (current is not null)
        {
            SettingsFormHelper.LoadSettings(_settingsPanel, current);
        }

        SettingsFormHelper.WireEscapeToCancel(this);
    }
    public UserSettings? GetUpdatedSettings()
    {
        if (ShowDialog() != DialogResult.OK)
        {
            return null;
        }

        try
        {
            return SettingsFormHelper.ReadSettings(_settingsPanel, _errorProvider);
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }
}
