using WorldCup.WinForms.Helpers;
using WorldCup.WinForms.Properties;
namespace WorldCup.WinForms.Controls;

public partial class SettingsPanel : UserControl
{
    public SettingsPanel()
    {
        InitializeComponent();
        if (!DesignMode)
        {
            ApplyLocalization();
        }
    }
    public void ApplyLocalization()
    {
        _championshipLabel.Text = Resources.Championship;
        _languageLabel.Text = Resources.Language;
        AcceptButton.Text = Resources.OK;
        DismissButton.Text = Resources.Cancel;
        ChampionshipComboBox.Items.Clear();
        ChampionshipComboBox.Items.AddRange(new object[] { Resources.Men, Resources.Women });
        LanguageComboBox.Items.Clear();
        LanguageComboBox.Items.AddRange(new object[] { Resources.English, Resources.Croatian });
        TextLayoutHelper.BindColumnWrapWidth(_championshipLabel, _layout, 0.38);
        TextLayoutHelper.BindColumnWrapWidth(_languageLabel, _layout, 0.38);
    }
}
