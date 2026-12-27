// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.DependencyInjection;
using MenMen.Background;
using MenMen.Pages;
using MenMen.Services;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;
using System.Formats.Tar;
using System.IO.Compression;
using Windows.Storage;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MenMen
{
    public sealed partial class MainWindow : Window
    {
        private AudioPlayerHost? audioPlayerHost;
        private bool processLaunched = false;

        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
            AppWindow.SetIcon("Assets/AppIcon.ico");
            Closed += MainWindow_Closed;

            RootGrid.Loaded += RootGrid_Loaded;
        }

        private void RootGrid_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is not UIElement root)
                return;

            RootGrid.Loaded -= RootGrid_Loaded;

            audioPlayerHost = Ioc.Default.GetRequiredService<AudioPlayerHost>();
            audioPlayerHost.Attach(root);
        }

        private async void MainWindow_Closed(object sender, WindowEventArgs args)
        {
            if (processLaunched)
                return;

            args.Handled = true;
            processLaunched = true;
            AppWindow.Hide();

            if (!await MenMenEngineManager.MutexExists())
                await LaunchProcesses();

            App.Current.Exit();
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

        private static async Task LaunchProcesses()
        {
            StorageFolder pythonFolder = await Microsoft.Windows.Storage.ApplicationData.GetDefault().LocalFolder.CreateFolderAsync("python", CreationCollisionOption.OpenIfExists);
            if (!File.Exists(Path.Combine(pythonFolder.Path, "python", "python.exe")))
            {
                StorageFile storageFile = await StorageFile.GetFileFromApplicationUriAsync(new("ms-appx:///Assets/PythonRuntime/cpython-3.15.3+20261215-x86_64-pc-windows-msvc-install_only.tar.gz"));
                string pyRuntimePath = storageFile.Path;
                await using GZipStream gZipStream = new(File.OpenRead(pyRuntimePath), CompressionMode.Decompress);
                TarFile.ExtractToDirectory(gZipStream, pythonFolder.Path, false);
            }

            string pythonExe = Path.Combine(pythonFolder.Path, "python", "python.exe");

            StorageFile pyModuleTxt = await StorageFile.GetFileFromApplicationUriAsync(new("ms-appx:///Assets/PythonModule/requirements.txt"));
            StorageFolder pythonProjFolder = await Microsoft.Windows.Storage.ApplicationData.GetDefault().LocalFolder.CreateFolderAsync("project", CreationCollisionOption.OpenIfExists);

            StorageFile copiedRequirements = await pyModuleTxt.CopyAsync(pythonProjFolder, "requirements.txt", NameCollisionOption.ReplaceExisting);

            StorageFile logFile = await pythonProjFolder.CreateFileAsync("men_men_engine.log", CreationCollisionOption.GenerateUniqueName);

            ProcessStartInfo installModule = new(pythonExe)
            {
                WorkingDirectory = pythonProjFolder.Path,
                Arguments = $"-m pip install -r \"{copiedRequirements.Path}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                StandardErrorEncoding = System.Text.Encoding.UTF8,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
            };

            object writeLock = new();

            using (Process install = new() { StartInfo = installModule, EnableRaisingEvents = true })
            {
                install.ErrorDataReceived += (s, e) =>
                {
                    if (e.Data is not null)
                    {
                        lock (writeLock)
                        {
                            string lines = e.Data.ReplaceLineEndings();
                            File.AppendAllText(logFile.Path, $"[ERR]: {lines}");
                            File.AppendAllText(logFile.Path, Environment.NewLine);
                        }
                    }
                };

                install.OutputDataReceived += (s, e) =>
                {
                    if (e.Data is not null)
                    {
                        lock (writeLock)
                        {
                            string lines = e.Data.ReplaceLineEndings();
                            File.AppendAllText(logFile.Path, $"[LOG]: {lines}");
                            File.AppendAllText(logFile.Path, Environment.NewLine);
                        }
                    }
                };

                install.Start();
                install.BeginErrorReadLine();
                install.BeginOutputReadLine();

                install.WaitForExitStatus();
            }

            ProcessStartInfo runScript = new(pythonExe)
            {
                WorkingDirectory = pythonProjFolder.Path,
                Arguments = "-m men_men_engine_tayra",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                StandardErrorEncoding = System.Text.Encoding.UTF8,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
            };

            await File.AppendAllTextAsync(logFile.Path, Environment.NewLine);

            using Process scriptRun = new()
            {
                StartInfo = runScript,
                EnableRaisingEvents = true,
            };

            scriptRun.ErrorDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    lock (writeLock)
                    {
                        string lines = e.Data.ReplaceLineEndings() + Environment.NewLine;
                        File.AppendAllText(logFile.Path, $"[ERR]: {lines}");
                    }
                }
            };

            scriptRun.OutputDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    lock (writeLock)
                    {
                        string lines = e.Data.ReplaceLineEndings() + Environment.NewLine;
                        File.AppendAllText(logFile.Path, $"[LOG]: {lines}");
                    }
                }
            };

            scriptRun.Start();
            scriptRun.BeginErrorReadLine();
            scriptRun.BeginOutputReadLine();

            // scriptRun.WaitForExit();
        }
    }
}
