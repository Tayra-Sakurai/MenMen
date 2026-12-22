// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;
using Windows.Devices.Enumeration;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage;

namespace MenMen.Services
{
    public static class AudioPlayerService
    {
        public static async Task<MediaPlayer> PlayFile(IStorageFile file)
        {
            DeviceInformation audioDevice = (await DeviceInformation.FindAllAsync(DeviceClass.AudioRender))
                .First();
            MediaSource mediaSource = MediaSource.CreateFromStorageFile(file);
            MediaPlayer mediaPlayer = new()
            {
                AutoPlay = false,
                Source = mediaSource,
                AudioDevice = audioDevice,
            };
            mediaPlayer.Play();
            return mediaPlayer;
        }
    }
}
