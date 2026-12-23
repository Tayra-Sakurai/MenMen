// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using MenMen.VoiceGuides;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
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

        private PointerEventHandler? pointerMovedHandler;
        private PointerEventHandler? pointerExitHandler;
        private WeakReference<UIElement>? lastSource;

        private string? currentKey;

        public void Attach(UIElement root)
        {
            if (ReferenceEquals(attachedElement, root))
                return;

            Detach();

            pointerMovedHandler = OnPointerMoved;
            pointerExitHandler = OnPointerExited;

            attachedElement = root;
            attachedElement.AddHandler(
                UIElement.PointerMovedEvent,
                pointerMovedHandler,
                true);
            attachedElement.AddHandler(
                UIElement.PointerExitedEvent,
                pointerExitHandler,
                true);
        }

        private void OnPointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (e.OriginalSource is not UIElement current)
                return;

            if (lastSource is not null &&
                lastSource.TryGetTarget(out UIElement? prev) &&
                ReferenceEquals(prev, current))
                return;

            string? key = FindVoiceGuideKey(current);

            if (string.Equals(key, currentKey, StringComparison.Ordinal))
                return;

            currentKey = key;

            if (!string.IsNullOrWhiteSpace(currentKey))
                voicePlayer.PlayKey(currentKey);
            else
                voicePlayer.Stop();
        }

        private void OnPointerExited(object sender, PointerRoutedEventArgs e)
        {
            currentKey = null;
            lastSource = null;
            voicePlayer.Stop();
        }

        private string? FindVoiceGuideKey(DependencyObject depObj)
        {
            DependencyObject? d = depObj;

            while (d is not null)
            {
                string audioKey = VoiceGuide.GetVoiceGuideKey(d);

                if (!string.IsNullOrEmpty(audioKey))
                    return audioKey;

                d = VisualTreeHelper.GetParent(d);
            }

            return null;
        }

        public void Detach()
        {
            if (attachedElement is null)
                return;

            if (pointerExitHandler is not null)
                attachedElement.RemoveHandler(
                    UIElement.PointerExitedEvent,
                    pointerExitHandler);

            if (pointerMovedHandler is not null)
                attachedElement.RemoveHandler(
                    UIElement.PointerMovedEvent,
                    pointerMovedHandler);

            attachedElement = null;
        }

        public void Dispose() => Detach();
    }
}
