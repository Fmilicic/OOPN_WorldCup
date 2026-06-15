using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using WorldCup.Data.Services;
using WorldCup.Wpf.Helpers;
using WorldCup.Wpf.ViewModels;
namespace WorldCup.Wpf.Controls;

public partial class PitchControl : UserControl
{
    private bool _playEntranceOnNextLayout;
    public static readonly DependencyProperty HomePlayersProperty = DependencyProperty.Register(nameof(HomePlayers), typeof(ObservableCollection<PitchPlayerViewModel>), typeof(PitchControl), new PropertyMetadata(null, OnPlayersChanged));

    public static readonly DependencyProperty AwayPlayersProperty = DependencyProperty.Register(nameof(AwayPlayers), typeof(ObservableCollection<PitchPlayerViewModel>), typeof(PitchControl), new PropertyMetadata(null, OnPlayersChanged));

    public static readonly DependencyProperty LayoutRequestedProperty = DependencyProperty.Register(nameof(LayoutRequested), typeof(Action<double, double>), typeof(PitchControl));

    public PitchControl()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            HomeItems.ItemsSource = HomePlayers;
            AwayItems.ItemsSource = AwayPlayers;
            ApplyPitchBackground();
        };
    }
    private void ApplyPitchBackground()
    {
        var pitchPath = BundledResourceFactory.EnsurePitchImage();
        if (!File.Exists(pitchPath))
        {
            return;
        }

        PitchCanvas.Background = new ImageBrush(new BitmapImage(new Uri(pitchPath, UriKind.Absolute)))
        {
            Stretch = Stretch.UniformToFill
        };
    }
    public ObservableCollection<PitchPlayerViewModel> HomePlayers
    {
        get => (ObservableCollection<PitchPlayerViewModel>)GetValue(HomePlayersProperty);
        set => SetValue(HomePlayersProperty, value);
    }
    public ObservableCollection<PitchPlayerViewModel> AwayPlayers
    {
        get => (ObservableCollection<PitchPlayerViewModel>)GetValue(AwayPlayersProperty);
        set => SetValue(AwayPlayersProperty, value);
    }
    public Action<double, double>? LayoutRequested
    {
        get => (Action<double, double>?)GetValue(LayoutRequestedProperty);
        set => SetValue(LayoutRequestedProperty, value);
    }
    private void PitchCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        var width = PitchCanvas.ActualWidth;
        var height = PitchCanvas.ActualHeight;
        PitchOutline.Width = width;
        PitchOutline.Height = height;
        Midline.X1 = 0;
        Midline.X2 = width;
        Midline.Y1 = height / 2;
        Midline.Y2 = height / 2;

        LayoutRequested?.Invoke(width, height);
        TryPlayEntranceAnimations();
    }
    public void RequestEntranceAnimation()
    {
        _playEntranceOnNextLayout = true;
        TryPlayEntranceAnimations();
    }
    private void TryPlayEntranceAnimations()
    {
        if (!_playEntranceOnNextLayout ||
            PitchCanvas.ActualWidth <= 0 ||
            PitchCanvas.ActualHeight <= 0 ||
            (HomePlayers.Count == 0 && AwayPlayers.Count == 0))
        {
            return;
        }

        _playEntranceOnNextLayout = false;
        PlayEntranceAnimations();
    }
    private void PlayEntranceAnimations()
    {
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            AnimateItems(HomeItems, enterFromTop: true);
            AnimateItems(AwayItems, enterFromTop: false);
        });
    }
    private static void AnimateItems(ItemsControl itemsControl, bool enterFromTop)
    {
        itemsControl.UpdateLayout();

        for (var index = 0; index < itemsControl.Items.Count; index++)
        {
            if (itemsControl.ItemContainerGenerator.ContainerFromIndex(index) is not FrameworkElement presenter)
            {
                continue;
            }

            if (presenter.DataContext is not PitchPlayerViewModel player)
            {
                continue;
            }

            PitchEntranceAnimationHelper.Play(presenter, enterFromTop, index, player.ShirtNumber + player.FormationRow * 31);
        }
    }
    private static void OnPlayersChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PitchControl control)
        {
            return;
        }

        if (e.Property == HomePlayersProperty)
        {
            control.HomeItems.ItemsSource = e.NewValue as ObservableCollection<PitchPlayerViewModel>;
        }
        else if (e.Property == AwayPlayersProperty)
        {
            control.AwayItems.ItemsSource = e.NewValue as ObservableCollection<PitchPlayerViewModel>;
        }
    }
}
