// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Formats.Tar;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using Windows.ApplicationModel.Background;
using Windows.Storage;

namespace MenMen.Background
{
    [Guid("B7277BBB-3A17-4028-946F-51AF93439747")]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.None)]
    [ComSourceInterfaces(typeof(IBackgroundTask))]
    public partial class ProcessingTask : IBackgroundTask
    {
        [MTAThread]
        public async void Run(IBackgroundTaskInstance instance)
        {
            BackgroundTaskDeferral deferral = instance.GetDeferral();

            await LaunchProcesses();

            deferral.Complete();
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

            ProcessStartInfo processStartInfo = new(pythonExe)
            {
                WorkingDirectory = pythonProjFolder.Path,
                Arguments = "-m ensurepip",
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            Process? ensurePip = Process.Start(processStartInfo);
            ensurePip?.WaitForExit(300000);

            ProcessStartInfo installModule = new(pythonExe)
            {
                WorkingDirectory = pythonProjFolder.Path,
                Arguments = "-m pip install -r requirements.txt",
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            Process? installation = Process.Start(installModule);
            installation?.WaitForExit(600000);

            ProcessStartInfo runScript = new(pythonExe)
            {
                WorkingDirectory = pythonProjFolder.Path,
                Arguments = "-m men_men_engine_tayra",
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            Process.Start(runScript);
        }
    }
}
