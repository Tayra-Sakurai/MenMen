// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.DependencyInjection;
using MenMen.Services;
using MenMen.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Windows.Media.Playback;
using Windows.Storage;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MenMen.Pages
{
    public sealed partial class AboutPage : Page
    {
        private DependenciesViewModel? viewModel;
        private MediaPlayer? player;

        public AboutPage()
        {
            InitializeComponent();

            LoadBtn.PointerEntered += LoadBtn_PointerEntered;
            LoadBtn.PointerExited += LoadBtn_PointerExited;
        }

        private void LoadBtn_PointerExited(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
        {
            if (player?.PlaybackSession is not null)
            {
                if (player.PlaybackSession.CanPause)
                    player.Pause();
            }
        }

        private async void LoadBtn_PointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
        {
            StorageFile storageFile = await StorageFile.GetFileFromApplicationUriAsync(new("ms-appx:///Assets/GuideVoices/sync_guide.wav"));
            player = await AudioPlayerService.PlayFile(storageFile);
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            viewModel = Ioc.Default.GetRequiredService<DependenciesViewModel>();
            await viewModel.LoadAsync();
        }
    }
}
