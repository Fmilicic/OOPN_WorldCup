using System.Windows;
using System.Windows.Input;
using WorldCup.Wpf.Helpers;
using WorldCup.Wpf.ViewModels;
namespace WorldCup.Wpf.Views;

public partial class PlayerDetailsWindow : Window
{
    public PlayerDetailsWindow(PlayerDetailsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Loaded += (_, _) => WindowAnimationHelper.PlayPlayerOpenAnimation(this);
        KeyDown += OnKeyDown;
    }
    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
        }
    }
}
