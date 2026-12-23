// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.DependencyInjection;
using MenMen.Background;
using MenMen.Services;
using MenMen.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.ML;
using Microsoft.ML;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using OllamaSharp;
using Purirun.Configs;
using Purirun.Contexts;
using Purirun.Extensions;
using Purirun.ML;
using Purirun.Models;
using Purirun.ViewModels;
using Windows.ApplicationModel.Background;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MenMen
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        public Window? Window { get; set; }

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();

            Ioc.Default.ConfigureServices(GetService());
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected async override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            await MenMenEngineManager.StopIfRunningAsync();

            EnsureSharedDirectoryCreated();

            using (PurirunContext context = Ioc.Default.GetRequiredService<IDbContextFactory<PurirunContext>>().CreateDbContext())
            {
                context.Database.Migrate();
            }

            Window = new MainWindow();
            Window.Activate();
        }

        private static IServiceProvider GetService()
        {
            ServiceCollection services = new();

            IPropertySet settings = Microsoft.Windows.Storage.ApplicationData.GetDefault().LocalSettings.Values;

            services.AddEmbeddingGenerator(
                new OllamaApiClient(
                    new Uri("http://localhost:11434"),
                    "qwen3-embedding:8b"))
                .ConfigureOptions(options =>
                {
                    options.Dimensions = 128;
                });

            string dbPath = (settings["DbPath"] as string) ?? Path.Combine(Microsoft.Windows.Storage.ApplicationData.GetDefault().LocalFolder.Path, "Purirun.sqlite3");

            services.AddDbContextFactory<PurirunContext>(
                optionsBuilder => optionsBuilder.UseSqlite(
                    $"Data Source={dbPath}"));

            if (File.Exists(PathsConfig.OnnxFilePath))
            {
                services.AddPredictionEnginePool<OnnxInput, OnnxOutput>()
                    .FromOnnxFile(
                        PathsConfig.OnnxFilePath,
                        new string[] { "output" },
                        new string[] { "input" });
                services.AddSingleton<IMachineLearningService<int, Item>, PurirunMachineLearningService>();
            }

            services.AddSingleton<IDataEntryService, PurirunDataEntryService>();

            services.AddTransient<CategoriesViewModel>();
            services.AddTransient<CategoryViewModel>();
            services.AddTransient<FinancialStatusesViewModel>();
            services.AddTransient<FinancialStatusViewModel>();
            services.AddTransient<ItemsViewModel>();
            services.AddTransient<ItemViewModel>();
            services.AddTransient<HomeViewModel>();

            services.AddTransient<DependenciesViewModel>();
            services.AddTransient<SettingsViewModel>();

            services.AddSingleton<IVoicePlayer, MediaPlayerVoicePlayer>(
                sp => new()
                {
                    IsEnabled = settings["VoiceGuideEnabled"] is true,
                    DeviceId = settings["DeviceId"] as string,
                });
            services.AddSingleton<AudioPlayerHost>();

            return services.BuildServiceProvider();
        }

        private static void EnsureSharedDirectoryCreated()
        {
            IPropertySet settings = Microsoft.Windows.Storage.ApplicationData.GetDefault().LocalSettings.Values;
            if (settings["Initiated"] is not true)
            {
                string[] folders = new string[3] { PathsConfig.ConfigPath, PathsConfig.DataPath, PathsConfig.OnnxPath };
                foreach (string folder in folders)
                {
                    if (Directory.Exists(folder))
                        continue;
                    Directory.CreateDirectory(folder);
                }
            }
        }

        public static new App Current => (App)Application.Current;
    }
}
