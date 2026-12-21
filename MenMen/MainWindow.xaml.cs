// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using MenMen.Pages;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.Background;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MenMen
{
    public sealed partial class MainWindow : Window
    {
        private ApplicationTrigger? trigger;
        private BackgroundTaskRegistration? taskRegistration;

        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
            AppWindow.SetIcon("Assets/AppIcon.ico");

            RegisterBackgroundTask();
            Closed += MainWindow_Closed;
        }

        private async void MainWindow_Closed(object sender, WindowEventArgs args)
        {
            args.Handled = true;
            AppWindow.Hide();

            taskRegistration?.Completed += MainWindow_Completed;

            await trigger?.RequestAsync();

            if (taskRegistration is null)
                App.Current.Exit();
        }

        private void MainWindow_Completed(BackgroundTaskRegistration sender, BackgroundTaskCompletedEventArgs args)
        {
            DispatcherQueue.TryEnqueue(() => App.Current.Exit());
        }

        private async void RegisterBackgroundTask()
        {
            await BackgroundExecutionManager.RequestAccessAsync();

            IReadOnlyDictionary<Guid, IBackgroundTaskRegistration> pairs = BackgroundTaskRegistration.AllTasks;
            foreach (KeyValuePair<Guid, IBackgroundTaskRegistration> pair in pairs)
            {
                IBackgroundTaskRegistration backgroundTaskRegistration = pair.Value;
                backgroundTaskRegistration.Unregister(true);
            }

            Microsoft.Windows.ApplicationModel.Background.BackgroundTaskBuilder builder = new()
            {
                Name = "MenMenEngineLauncher",
            };
            trigger = new();
            builder.SetTrigger(trigger);
            SystemCondition systemCondition = new(SystemConditionType.InternetAvailable);
            SystemCondition userCondition = new(SystemConditionType.UserPresent);
            builder.AddCondition(systemCondition);
            builder.AddCondition(userCondition);
            builder.SetTaskEntryPointClsid(typeof(Background.ProcessingTask).GUID);
            taskRegistration = builder.Register();
        }

        private void TitleBar_PaneToggleRequested(TitleBar sender, object args)
        {
            NavView.IsPaneOpen = !NavView.IsPaneOpen;
        }

        private void TitleBar_BackRequested(TitleBar sender, object args)
        {
            NavFrame.GoBack();
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected)
            {
                NavFrame.Navigate(typeof(SettingsPage));
            }
            else if (args.SelectedItem is NavigationViewItem item)
            {
                switch (item.Tag)
                {
                    case "home":
                        NavFrame.Navigate(typeof(HomePage));
                        break;
                    case "about":
                        NavFrame.Navigate(typeof(AboutPage));
                        break;
                    case "categories":
                        NavFrame.Navigate(typeof(CategoriesPage));
                        break;
                    case "status":
                        NavFrame.Navigate(typeof(FinancialStatuses));
                        break;
                    case "items":
                        NavFrame.Navigate(typeof(ItemsPage));
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown navigation item tag: {item.Tag}");
                }
            }
        }
    }
}
