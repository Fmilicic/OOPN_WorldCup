using System.Windows;
using System.Windows.Input;
using WorldCup.Data.Enums;
namespace WorldCup.Wpf.Views;

public partial class PhotoDownloadWindow : Window
{
    public PlayerPhotoDownloadScope? SelectedScope { get; private set; }

    public PhotoDownloadWindow(IReadOnlyList<PhotoDownloadOption> options)
    {
        InitializeComponent();
        OptionsList.ItemsSource = options;
        var defaultIndex = 0;
        for (var index = 0; index < options.Count; index++)
        {
            if (options[index].IsEnabled)
            {
                defaultIndex = index;
                break;
            }
        }

        OptionsList.SelectedIndex = defaultIndex;

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                DialogResult = false;
                Close();
            }
        };
    }
    private void DownloadButton_Click(object sender, RoutedEventArgs e)
    {
        if (OptionsList.SelectedItem is not PhotoDownloadOption option || !option.IsEnabled)
        {
            return;
        }

        SelectedScope = option.Scope;
        DialogResult = true;
        Close();
    }
}
public sealed record PhotoDownloadOption(PlayerPhotoDownloadScope Scope, string Label, int MissingCount, bool IsEnabled)
{
    public string DisplayText => MissingCount > 0 ? $"{Label} ({MissingCount})" : Label;
}
