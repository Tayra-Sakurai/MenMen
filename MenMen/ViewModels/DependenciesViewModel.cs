// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DemaConsulting.SpdxModel;
using DemaConsulting.SpdxModel.IO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Windows.Storage;

namespace MenMen.ViewModels
{
    public partial class DependenciesViewModel : ObservableObject
    {
        public ObservableCollection<SpdxPackage> Packages { get; } = [];

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            StorageFile jsonFile = await StorageFile.GetFileFromApplicationUriAsync(new("ms-appx:///Assets/Metadata/Tayra-Sakurai_MenMen.json"));
            string json = await FileIO.ReadTextAsync(jsonFile, Windows.Storage.Streams.UnicodeEncoding.Utf8);
            SpdxDocument spdxDocument = Spdx2JsonDeserializer.Deserialize(json);
            Packages.Clear();

            IEnumerable<SpdxPackage> spdxPackages = spdxDocument.Packages
                .OrderBy(s => s.Name);

            foreach (SpdxPackage package in spdxPackages)
                Packages.Add(package);
        }
    }
}
