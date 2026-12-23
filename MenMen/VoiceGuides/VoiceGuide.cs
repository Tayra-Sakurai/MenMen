// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Text;

namespace MenMen.VoiceGuides
{
    public class VoiceGuide : DependencyObject
    {
        public static DependencyProperty VoiceGuideKeyProperty { get; } = DependencyProperty.RegisterAttached(
            "VoiceGuideKey",
            typeof(string),
            typeof(VoiceGuide),
            new(string.Empty));

        public static string GetVoiceGuideKey(DependencyObject element)
        {
            return (string)element.GetValue(VoiceGuideKeyProperty);
        }

        public static void SetVoiceGuideKey(DependencyObject element, string value)
        {
            element.SetValue(VoiceGuideKeyProperty, value);
        }
    }
}
