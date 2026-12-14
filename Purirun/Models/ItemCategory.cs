// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Models
{
    public class ItemCategory
    {
        public int Category { get; set; }
        public float[] Item { get; set; } = new float[128];
    }
}
