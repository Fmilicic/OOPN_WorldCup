using System.Windows;
using WorldCup.Data.Enums;
namespace WorldCup.Wpf.Services;

public static class LanguageResourceService
{
    public static void Apply(AppLanguage language)
    {
        if (Application.Current is null)
        {
            return;
        }

        var dictionary = new ResourceDictionary
        {
            Source = new Uri(language == AppLanguage.Croatian ? "Resources/Strings.hr.xaml" : "Resources/Strings.en.xaml", UriKind.Relative)
        };

        Application.Current.Resources.MergedDictionaries.Clear();
        Application.Current.Resources.MergedDictionaries.Add(dictionary);
    }
}
