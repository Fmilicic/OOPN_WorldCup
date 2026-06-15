using System.ComponentModel;
using WorldCup.Data.Models;
using WorldCup.WinForms.Properties;
namespace WorldCup.WinForms.Forms;

public sealed partial class InitialSettingsForm : Form
{
    public InitialSettingsForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            ConfigureRuntime();
        }
    }
    private void ConfigureRuntime()
    {
        Text = Resources.InitialSettingsTitle;
        _settingsPanel.ApplyLocalization();
        _settingsPanel.ChampionshipComboBox.SelectedIndex = 0;
        _settingsPanel.LanguageComboBox.SelectedIndex = 0;
        SettingsFormHelper.WireEscapeToCancel(this);
    }
    public UserSettings? GetConfirmedSettings()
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
