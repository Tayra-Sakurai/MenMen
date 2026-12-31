// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Messaging;
using MenMen.Messages;
using MenMen.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Windows.ApplicationModel.Resources;
using Microsoft.Windows.Storage.Pickers;
using Windows.Storage;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MenMen.Pages
{
    public sealed partial class SettingsPage : Page, IRecipient<FilePickMessage>
    {
        private SettingsViewModel? viewModel;

        public SettingsPage()
        {
            InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            viewModel = Ioc.Default.GetRequiredService<SettingsViewModel>();
            await viewModel.LoadAsync();

            WeakReferenceMessenger.Default.Register(this);
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            WeakReferenceMessenger.Default.UnregisterAll(this);

            base.OnNavigatedFrom(e);
        }

        private static async Task<IStorageFile?> PickFileAsync()
        {
            ResourceLoader resourceLoader = new();

            FileSavePicker fileOpenPicker = new(App.Current.Window!.AppWindow.Id)
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                FileTypeChoices =
                {
                    {resourceLoader.GetString("DbFile"), new List<string> { ".db", ".sqlite3" } },
                },
                DefaultFileExtension = ".sqlite3",
                SuggestedFileName = "Purirun",
            };

            PickFileResult result = await fileOpenPicker.PickSaveFileAsync();
            if (result is not null)
            {
                return await StorageFile.GetFileFromPathAsync(result.Path);
            }
            else
            {
                return null;
            }    
        }

        public void Receive(FilePickMessage message)
        {
            message.Reply(PickFileAsync());
        }
    }
}
