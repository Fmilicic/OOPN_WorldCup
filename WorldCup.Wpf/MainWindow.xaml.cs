using System.ComponentModel;
using System.Windows;
using WorldCup.Data.Models;
using WorldCup.Wpf.Resources;
using WorldCup.Wpf.Services;
using WorldCup.Wpf.ViewModels;
using WorldCup.Wpf.Views;
namespace WorldCup.Wpf;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly ThemeService _themeService;

    public MainWindow(MainViewModel viewModel, ThemeService themeService, WpfDisplaySettings displaySettings)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _themeService = themeService;
        DataContext = viewModel;

        MainViewModel.ApplyWindowSettings(this, displaySettings);
        Loaded += async (_, _) => await viewModel.InitializeAsync();
        viewModel.MatchChanged += (_, _) => Dispatcher.BeginInvoke(() => RefreshPitchLayout(animateEntrance: true));
        Closing += OnClosing;
    }
    private void PitchControl_LayoutRequested(double width, double height) =>
        _viewModel.UpdatePitchLayout(width, height);

    private void RefreshPitchLayout(bool animateEntrance = false)
    {
        _viewModel.UpdatePitchLayout(PitchControl.ActualWidth, PitchControl.ActualHeight);
        if (animateEntrance) PitchControl.RequestEntranceAnimation();
    }
    private void AboutMenuItem_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show(LocalizedStrings.Get("AppSubtitle"), LocalizedStrings.Get("About"), MessageBoxButton.OK, MessageBoxImage.Information);

    private void ExitMenuItem_Click(object sender, RoutedEventArgs e) => Close();

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!ConfirmDialogWindow.Ask( this, LocalizedStrings.Get("ConfirmExit"), LocalizedStrings.Get("ConfirmExitTitle"))) e.Cancel = true;
    }
}
