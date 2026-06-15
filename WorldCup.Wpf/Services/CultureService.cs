using System.Globalization;
using WorldCup.Data.Enums;
namespace WorldCup.Wpf.Services;

public static class CultureService
{
    public static void Apply(AppLanguage language)
    {
        var cultureName = language == AppLanguage.Croatian ? "hr-HR" : "en-US";
        var culture = new CultureInfo(cultureName);
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }
}
