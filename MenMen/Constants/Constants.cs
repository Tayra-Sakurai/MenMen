// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace MenMen.Constants
{
    internal static class Constants
    {
        internal static IDictionary<string, Uri> AudioTracks = new Dictionary<string, Uri>()
        {
            { "Add", new("ms-appx:///Assets/GuideVoices/add_guide.wav") },
            { "DeleteCfm", new("ms-appx:///Assets/GuideVoices/delete_go_guide.wav") },
            { "DeleteMessage", new("ms-appx:///GuideVoices/deletecfm_guide_1.wav") },
            { "Invoke", new("ms-appx:///Assets/GuideVoices/detail_guide.wav") },
            { "Filter", new("ms-appx:///Assets/GuideVoices/filter_guide.wav") },
            { "PickAFile", new("ms-appx:///Assets/GuideVoices/pick_file_guide.wav") },
            { "Save", new("ms-appx:///Assets/GuideVoices/save_guide.wav") },
            { "Load", new("ms-appx:///Assets/GuideVoices/sync_guide.wav") },
        };
    }
}
