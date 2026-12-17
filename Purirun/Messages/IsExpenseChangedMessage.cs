// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Messages
{
    public class IsExpenseChangedMessage : ValueChangedMessage<bool>
    {
        public IsExpenseChangedMessage(bool value)
            : base(value) { }
    }
}
