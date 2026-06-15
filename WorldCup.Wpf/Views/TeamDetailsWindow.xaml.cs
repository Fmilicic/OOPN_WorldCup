using System.Windows;
using System.Windows.Input;
using WorldCup.Wpf.Helpers;
using WorldCup.Wpf.ViewModels;
namespace WorldCup.Wpf.Views;

public partial class TeamDetailsWindow : Window
{
    public TeamDetailsWindow(TeamDetailsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Loaded += (_, _) => WindowAnimationHelper.PlayTeamOpenAnimation(this);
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
