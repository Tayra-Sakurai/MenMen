// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using MenMen.VoiceGuides;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Text;

namespace MenMen.Services
{
    public sealed partial class AudioPlayerHost(IVoicePlayer voicePlayer) : IDisposable
    {
        private readonly IVoicePlayer voicePlayer = voicePlayer;

        private UIElement? attachedElement;

        public void Attach(UIElement root)
        {
            if (ReferenceEquals(attachedElement, root))
                return;

            attachedElement = root;
            attachedElement.AddHandler(
                UIElement.GettingFocusEvent,
                new RoutedEventHandler(OnPointerEntered),
                true);

            attachedElement.AddHandler(
                UIElement.LosingFocusEvent,
                new RoutedEventHandler(OnPointerExited),
                true);
        }

        public void Detach()
        {
            if (attachedElement is null)
                return;

            attachedElement.RemoveHandler(
                UIElement.PointerEnteredEvent,
                new RoutedEventHandler(OnPointerEntered));
            attachedElement.RemoveHandler(
                UIElement.PointerExitedEvent,
                new RoutedEventHandler(OnPointerExited));
            attachedElement = null;
        }

        private void OnPointerEntered(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is not UIElement current)
                return;

            DependencyObject? depObj = current;

            string? audioKey = null;
            while (depObj is not null)
            {
                audioKey = VoiceGuide.GetVoiceGuideKey(current);

                if (!string.IsNullOrWhiteSpace(audioKey))
                    break;

                depObj = VisualTreeHelper.GetParent(depObj);
            }

            if (!string.IsNullOrWhiteSpace(audioKey))
                voicePlayer.PlayKey(audioKey);
        }

        private void OnPointerExited(object sender, RoutedEventArgs e)
        {
            voicePlayer.Stop();
        }

        public void Dispose() => Detach();
    }
}
