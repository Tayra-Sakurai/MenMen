// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Models
{
    public class OnnxInput
    {
        [ColumnName("input")]
        [VectorType(128)]
        public float[] Vector { get; set; } = new float[128];
    }
}
