// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Models
{
    public class ModelBase
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public float[] Vector { get; set; } = new float[128];
        public bool IsDeleted { get; set; } = false;
    }
}
