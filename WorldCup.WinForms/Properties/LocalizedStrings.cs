using System.Globalization;
namespace WorldCup.WinForms.Properties;

public static class LocalizedStrings
{
    public static string Get(string key) =>
        Resources.ResourceManager.GetString(key, Resources.Culture) ?? key;
}
