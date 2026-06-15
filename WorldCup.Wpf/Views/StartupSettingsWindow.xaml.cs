using System.Windows;
using System.Windows.Input;
using WorldCup.Data.Enums;
using WorldCup.Data.Models;
using WorldCup.Wpf.Resources;
namespace WorldCup.Wpf.Views;

public partial class StartupSettingsWindow : Window
{
    private readonly UserSettings? _existingUser;
    private readonly WpfDisplaySettings? _existingWpf;
    private readonly bool _showChampionship;
    private readonly bool _showLanguage;
    private readonly bool _showDisplay;

    public UserSettings? ConfirmedUserSettings { get; private set; }
    public WpfDisplaySettings? ConfirmedWpfSettings { get; private set; }

    public StartupSettingsWindow(
        UserSettings? existingUser,
        WpfDisplaySettings? existingWpf,
        bool showChampionship,
        bool showLanguage,
        bool showDisplay)
    {
        InitializeComponent();
        _existingUser = existingUser;
        _existingWpf = existingWpf;
        _showChampionship = showChampionship;
        _showLanguage = showLanguage;
        _showDisplay = showDisplay;

        ChampionshipComboBox.Items.Add(LocalizedStrings.Get("Men"));
        ChampionshipComboBox.Items.Add(LocalizedStrings.Get("Women"));
        LanguageComboBox.Items.Add(LocalizedStrings.Get("English"));
        LanguageComboBox.Items.Add(LocalizedStrings.Get("Croatian"));
        ResolutionComboBox.Items.Add("1280x720");
        ResolutionComboBox.Items.Add("1600x900");
        ResolutionComboBox.Items.Add("1920x1080");

        ChampionshipComboBox.SelectedIndex = existingUser?.Championship == Championship.Women ? 1 : 0;
        LanguageComboBox.SelectedIndex = existingUser?.Language == AppLanguage.Croatian ? 1 : 0;
        FullscreenCheckBox.IsChecked = existingWpf?.Fullscreen ?? false;
        ResolutionComboBox.SelectedItem = existingWpf?.Resolution ?? "1280x720";
        ResolutionComboBox.IsEnabled = FullscreenCheckBox.IsChecked != true;
        FullscreenCheckBox.Checked += (_, _) => ResolutionComboBox.IsEnabled = false;
        FullscreenCheckBox.Unchecked += (_, _) => ResolutionComboBox.IsEnabled = true;

        ChampionshipPanel.Visibility = showChampionship ? Visibility.Visible : Visibility.Collapsed;
        LanguagePanel.Visibility = showLanguage ? Visibility.Visible : Visibility.Collapsed;
        DisplayPanel.Visibility = showDisplay ? Visibility.Visible : Visibility.Collapsed;

        if (!showChampionship && !showLanguage && showDisplay)
        {
            Title = LocalizedStrings.Get("DisplayMode");
        }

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
        ConfirmedUserSettings = new UserSettings
        {
            Championship = _showChampionship ? ChampionshipComboBox.SelectedIndex == 1 ? Championship.Women : Championship.Men : _existingUser?.Championship ?? Championship.Men,
            Language = _showLanguage ? LanguageComboBox.SelectedIndex == 1 ? AppLanguage.Croatian : AppLanguage.English : _existingUser?.Language ?? AppLanguage.English,
            IsSet = true
        };

        ConfirmedWpfSettings = new WpfDisplaySettings
        {
            Fullscreen = _showDisplay ? FullscreenCheckBox.IsChecked == true : _existingWpf?.Fullscreen ?? false,
            Resolution = _showDisplay ? ResolutionComboBox.SelectedItem?.ToString() ?? "1280x720" : _existingWpf?.Resolution ?? "1280x720",
            IsSet = true
        };

        DialogResult = true;
        Close();
    }
}
