using System.Windows;
using System.Windows.Input;
using WorldCup.Data.Enums;
using WorldCup.Data.Models;
using WorldCup.Data.Services;
using WorldCup.Wpf.Resources;
namespace WorldCup.Wpf.Views;

public partial class SettingsWindow : Window
{
    private readonly WorldCupService _service;

    public UserSettings? UpdatedSettings { get; private set; }
    public WpfDisplaySettings? UpdatedWpfSettings { get; private set; }

    public SettingsWindow(WorldCupService service, UserSettings current, WpfDisplaySettings wpfSettings)
    {
        InitializeComponent();
        _service = service;

        ChampionshipComboBox.Items.Add(LocalizedStrings.Get("Men"));
        ChampionshipComboBox.Items.Add(LocalizedStrings.Get("Women"));
        LanguageComboBox.Items.Add(LocalizedStrings.Get("English"));
        LanguageComboBox.Items.Add(LocalizedStrings.Get("Croatian"));
        ResolutionComboBox.Items.Add("1280x720");
        ResolutionComboBox.Items.Add("1600x900");
        ResolutionComboBox.Items.Add("1920x1080");

        ChampionshipComboBox.SelectedIndex = current.Championship == Championship.Women ? 1 : 0;
        LanguageComboBox.SelectedIndex = current.Language == AppLanguage.Croatian ? 1 : 0;
        FullscreenCheckBox.IsChecked = wpfSettings.Fullscreen;
        ResolutionComboBox.SelectedItem = wpfSettings.Resolution;
        ResolutionComboBox.IsEnabled = !wpfSettings.Fullscreen;
        FullscreenCheckBox.Checked += (_, _) => ResolutionComboBox.IsEnabled = false;
        FullscreenCheckBox.Unchecked += (_, _) => ResolutionComboBox.IsEnabled = true;

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                DialogResult = false;
                Close();
            }
        };
    }
    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        UpdatedSettings = new UserSettings
        {
            Championship = ChampionshipComboBox.SelectedIndex == 1 ? Championship.Women : Championship.Men,
            Language = LanguageComboBox.SelectedIndex == 1 ? AppLanguage.Croatian : AppLanguage.English,
            IsSet = true
        };

        UpdatedWpfSettings = new WpfDisplaySettings
        {
            Fullscreen = FullscreenCheckBox.IsChecked == true,
            Resolution = ResolutionComboBox.SelectedItem?.ToString() ?? "1280x720",
            IsSet = true
        };

        _service.Preferences.SaveUserSettings(UpdatedSettings);
        _service.Preferences.SaveWpfSettings(UpdatedWpfSettings.Fullscreen, UpdatedWpfSettings.Resolution);
        DialogResult = true;
        Close();
    }
}
