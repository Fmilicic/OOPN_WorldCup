using System.Windows;
using WorldCup.Data;
using WorldCup.Data.Models;
using WorldCup.Data.Services;
using WorldCup.Wpf.Resources;
using WorldCup.Wpf.Services;
using WorldCup.Wpf.Views;
namespace WorldCup.Wpf;

public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        WorldCupPaths.InitializeFromBaseDirectory(AppDomain.CurrentDomain.BaseDirectory);

        BundledResourceFactory.EnsureAll();

        var themeService = new ThemeService();
        themeService.Load();

        var service = WorldCupService.CreateDefault();
        var userSettings = service.Preferences.LoadUserSettings();
        var wpfSettings = service.Preferences.LoadWpfSettings();

        if (!userSettings.IsSet || !wpfSettings.IsSet)
        {
            CultureService.Apply(userSettings.IsSet ? userSettings.Language : Data.Enums.AppLanguage.English);
            LanguageResourceService.Apply(userSettings.IsSet ? userSettings.Language : Data.Enums.AppLanguage.English);

            var startup = new StartupSettingsWindow(
                userSettings.IsSet ? userSettings : null,
                wpfSettings.IsSet ? wpfSettings : null,
                !userSettings.IsSet,
                !userSettings.IsSet,
                !wpfSettings.IsSet);

            if (startup.ShowDialog() != true ||
                startup.ConfirmedUserSettings is null ||
                startup.ConfirmedWpfSettings is null)
            {
                Shutdown();
                return;
            }

            userSettings = startup.ConfirmedUserSettings;
            wpfSettings = startup.ConfirmedWpfSettings;
            service.Preferences.SaveUserSettings(userSettings);
            service.Preferences.SaveWpfSettings(wpfSettings.Fullscreen, wpfSettings.Resolution);
        }

        CultureService.Apply(userSettings.Language);
        LanguageResourceService.Apply(userSettings.Language);

        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show(args.Exception.Message, LocalizedStrings.Get("ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        var viewModel = new ViewModels.MainViewModel(service, themeService, userSettings);
        MainWindow = new MainWindow(viewModel, themeService, wpfSettings);
        MainWindow.Show();
    }
}
