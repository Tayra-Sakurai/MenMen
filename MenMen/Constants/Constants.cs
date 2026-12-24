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
            { "Update", new("ms-appx:///Assets/GuideVoices/update_audio_list_guide.wav") },
            { "AmountI", new("ms-appx:///Assets/GuideVoices/amount_input.wav") },
            { "BudgetI", new("ms-appx:///Assets/GuideVoices/budget_input.wav") },
            { "CategoryC", new("ms-appx:///Assets/GuideVoices/category_combobox.wav") },
            { "DateI", new("ms-appx:///Assets/GuideVoices/date_select.wav") },
            { "AudioGuideS", new("ms-appx:///Assets/GuideVoices/enable_audio_guide.wav") },
            { "ItemNameI", new("ms-appx:///Assets/GuideVoices/item_name_input.wav") },
            { "CategoryNameI", new("ms-appx:///Assets/GuideVoices/category_name_input.wav") },
            { "PaymentMethodNameI", new("ms-appx:///Assets/GuideVoices/payment_method_name_input.wav") },
            { "PaymentMethodC", new("ms-appx:///Assets/GuideVoices/payment_method_combobox.wav") },
            { "TimeI", new("ms-appx:///Assets/GuideVoices/time_select.wav") },
            { "AudioDeviceC", new("ms-appx:///Assets/GuideVoices/audio_device_combobox.wav") },
        };
    }
}
