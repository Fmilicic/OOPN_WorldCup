using WorldCup.Data;
using WorldCup.Data.Models;
using WorldCup.Data.Services;
using WorldCup.WinForms.Forms;
using WorldCup.WinForms.Properties;
using WorldCup.WinForms.Services;
namespace WorldCup.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) => ShowError(args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                ShowError(exception);
            }
        };

        WorldCupPaths.InitializeFromBaseDirectory(Application.StartupPath);

        BundledResourceFactory.EnsureAll();

        var themeService = new ThemeService();
        themeService.Load();

        var service = WorldCupService.CreateDefault();
        var settings = service.Preferences.LoadUserSettings();
        if (!settings.IsSet)
        {
            CultureService.Apply(settings.Language);
            settings = PromptForInitialSettings();
            if (settings is null)
            {
                return;
            }
            service.Preferences.SaveUserSettings(settings);
        }
        CultureService.Apply(settings.Language);
        Application.Run(new MainForm(service, themeService, settings));
    }
    private static UserSettings? PromptForInitialSettings()
    {
        while (true)
        {
            var form = new InitialSettingsForm();
            var settings = form.GetConfirmedSettings();
            if (settings is not null)
            {
                return settings;
            }

            var exit = ConfirmDialog.Ask(
                null,
                Resources.ConfirmExit,
                Resources.ConfirmExitTitle);

            if (exit)
            {
                return null;
            }
        }
    }
    private static void ShowError(Exception exception)
    {
        MessageBox.Show(
            exception.Message,
            Resources.ErrorTitle,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
