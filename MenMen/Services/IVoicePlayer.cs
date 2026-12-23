// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace MenMen.Services
{
    public interface IVoicePlayer : IDisposable
    {
        void Stop();
        void PlayKey(string key);
        bool IsEnabled { get; set; }
        string? DeviceId { get; set; }
    }
}
