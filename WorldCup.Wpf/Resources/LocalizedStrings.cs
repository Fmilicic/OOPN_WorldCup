using System.Windows;
namespace WorldCup.Wpf.Resources;

public static class LocalizedStrings
{
    public static string Get(string key)
    {
        if (Application.Current?.TryFindResource(key) is string value)
        {
            return value;
        }

        return key;
    }
}
