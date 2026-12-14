// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Configs
{
    public class PurirunConfig
    {
        public int[] Categories { get; set; } = Array.Empty<int>();
        public int NumCategories { get; set; } = 0;
    }
}
