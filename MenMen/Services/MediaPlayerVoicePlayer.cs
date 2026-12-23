// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;
using Windows.Devices.Enumeration;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace MenMen.Services
{
    public partial class MediaPlayerVoicePlayer(TimeSpan? debounceWindow = null) : IVoicePlayer
    {
        private readonly MediaPlayer mediaPlayer = new()
        {
            AutoPlay = false,
        };

        private readonly TimeSpan debounceWindow = debounceWindow ?? TimeSpan.FromMilliseconds(250);
        private readonly object gate = new();

        private bool disposed = false;
        private string? lastKey;
        private DateTimeOffset lastPlayedAt = DateTimeOffset.MinValue;

        public bool IsEnabled { get; set; } = true;
        public string? DeviceId
        {
            get => mediaPlayer.AudioDevice.Id;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;

                SetDeviceAsync(value).ConfigureAwait(false);
            }
        }

        private async Task SetDeviceAsync(string deviceId)
        {
            DeviceInformation deviceInformation = await DeviceInformation.CreateFromIdAsync(deviceId);

            mediaPlayer.AudioDevice = deviceInformation;
        }

        public void PlayKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key) ||
                disposed ||
                !IsEnabled)
                return;

            lock (gate)
            {
                DateTimeOffset now = DateTimeOffset.UtcNow;

                if (string.Equals(lastKey, key, StringComparison.Ordinal) &&
                    now - lastPlayedAt < debounceWindow)
                    return;

                if (!Constants.Constants.AudioTracks.TryGetValue(key, out Uri? uri))
                    return;

                MediaSource source = MediaSource.CreateFromUri(uri);
                mediaPlayer.Pause();
                mediaPlayer.Source = source;

                mediaPlayer.PlaybackSession.Position = TimeSpan.Zero;

                TimeSpan duration = source.Duration ?? TimeSpan.Zero;
                lastPlayedAt = now + duration;
                mediaPlayer.Play();

                lastKey = key;
            }
        }

        public void Stop()
        {
            lock (gate)
            {
                if (disposed)
                    return;

                mediaPlayer.Pause();

                lastKey = null;
                lastPlayedAt = DateTimeOffset.UtcNow;
            }
        }

        public void Dispose()
        {
            lock (gate)
            {
                if (disposed)
                    return;

                disposed = true;
                mediaPlayer.Pause();
                mediaPlayer.Dispose();
            }
        }
    }
}
