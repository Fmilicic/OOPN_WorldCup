using WorldCup.Data.Enums;
using WorldCup.Data.Models;
using WorldCup.WinForms.Controls;
using WorldCup.WinForms.Properties;
namespace WorldCup.WinForms.Forms;

internal static class SettingsFormHelper
{
    public static void LoadSettings(SettingsPanel panel, UserSettings settings)
    {
        panel.ChampionshipComboBox.SelectedIndex = settings.Championship == Championship.Women ? 1 : 0;
        panel.LanguageComboBox.SelectedIndex = settings.Language == AppLanguage.Croatian ? 1 : 0;
    }
    public static UserSettings ReadSettings(SettingsPanel panel, ErrorProvider errorProvider)
    {
        if (panel.ChampionshipComboBox.SelectedIndex < 0)
        {
            errorProvider.SetError(panel.ChampionshipComboBox, Resources.Championship);
            panel.ChampionshipComboBox.Focus();
            throw new InvalidOperationException();
        }

        if (panel.LanguageComboBox.SelectedIndex < 0)
        {
            errorProvider.SetError(panel.LanguageComboBox, Resources.Language);
            panel.LanguageComboBox.Focus();
            throw new InvalidOperationException();
        }

        return new UserSettings
        {
            Championship = panel.ChampionshipComboBox.SelectedIndex == 1 ? Championship.Women : Championship.Men,
            Language = panel.LanguageComboBox.SelectedIndex == 1 ? AppLanguage.Croatian : AppLanguage.English,
            IsSet = true
        };
    }
    public static void WireEscapeToCancel(Form form)
    {
        form.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                form.DialogResult = DialogResult.Cancel;
                form.Close();
            }
        };
    }
}
