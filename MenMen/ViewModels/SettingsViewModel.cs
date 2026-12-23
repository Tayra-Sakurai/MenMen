// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MenMen.Messages;
using MenMen.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Windows.Devices.Enumeration;
using Windows.Foundation.Collections;
using Windows.Storage;

namespace MenMen.ViewModels
{
    public partial class SettingsViewModel(IVoicePlayer voicePlayer) : ObservableObject
    {
        private readonly IPropertySet settings = Microsoft.Windows.Storage.ApplicationData.GetDefault().LocalSettings.Values;
        private readonly IVoicePlayer voicePlayer = voicePlayer;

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
                voicePlayer.IsEnabled = value;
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

        public DeviceInformation? Device
        {
            get => settings["DeviceId"] is string { Length: > 0 } deviceId ? DeviceInformation.FirstOrDefault(di => di.Id == deviceId) : null;
            set
            {
                if (value is null)
                    return;

                if (settings["DeviceId"] is string deviceId)
                {
                    if (deviceId != value.Id)
                    {
                        settings["DeviceId"] = value.Id;
                        voicePlayer.DeviceId = deviceId;
                        OnPropertyChanged();
                    }
                    return;
                }

                settings["DeviceId"] = value.Id;
                OnPropertyChanged();
                voicePlayer.DeviceId = value.Id;
            }
        }

        public ObservableCollection<DeviceInformation> DeviceInformation { get; } = [];

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            DeviceInformation.Clear();

            foreach (DeviceInformation deviceInformation in await Windows.Devices.Enumeration.DeviceInformation.FindAllAsync(DeviceClass.AudioRender))
                DeviceInformation.Add(deviceInformation);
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
