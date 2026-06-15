using System.Windows;
using System.Windows.Input;
using WorldCup.Wpf.Resources;
namespace WorldCup.Wpf.Views;

public partial class ConfirmDialogWindow : Window
{
    public bool Confirmed { get; private set; }

    public ConfirmDialogWindow(string message, string title)
    {
        InitializeComponent();
        Title = title;
        MessageTextBlock.Text = message;
        YesButton.Content = LocalizedStrings.Get("Yes");
        NoButton.Content = LocalizedStrings.Get("No");

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                Confirmed = false;
                DialogResult = false;
                Close();
            }
        };
    }
    private void YesButton_Click(object sender, RoutedEventArgs e)
    {
        Confirmed = true;
        DialogResult = true;
        Close();
    }
    public static bool Ask(Window? owner, string message, string title)
    {
        var dialog = new ConfirmDialogWindow(message, title)
        {
            Owner = owner
        };
        dialog.ShowDialog();
        return dialog.Confirmed;
    }
}
