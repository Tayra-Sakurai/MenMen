// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MenMen.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Windows.Foundation.Collections;
using Windows.Storage;

namespace MenMen.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly IPropertySet settings;

        public SettingsViewModel()
        {
            settings = Microsoft.Windows.Storage.ApplicationData.GetDefault().LocalSettings.Values;
        }

        public string? DbPath
        {
            get => settings["DbPath"] as string;
            set
            {
                if (value == null)
                    return;

                if (settings["DbPath"] is string dbPath)
                {
                    if (dbPath != value)
                    {
                        settings["DbPath"] = value;
                        OnPropertyChanged();
                    }
                    return;
                }

                settings["DbPath"] = value;
                OnPropertyChanged();
            }
        }

        public bool VoiceGuideEnabled
        {
            get => settings["VoiceGuideEnabled"] is true;
            set
            {
                if (settings["VoiceGuideEnabled"] is not bool enabled)
                {
                    settings["VoiceGuideEnabled"] = value;
                    OnPropertyChanged();
                    return;
                }

                if (enabled != value)
                {
                    settings["VoiceGuideEnabled"] = value;
                    OnPropertyChanged();
                }
            }
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        private async Task GetDbFileAsync()
        {
            IStorageFile? dbFile = await WeakReferenceMessenger.Default.Send(new FilePickMessage());

            if (dbFile is not null)
            {
                DbPath = dbFile.Path;
                return;
            }
        }
    }
}
