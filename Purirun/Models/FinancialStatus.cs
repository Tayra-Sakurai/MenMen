// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Models
{
    public class FinancialStatus : ModelBase
    {
        public ICollection<Item> Items { get; } = new HashSet<Item>();
        public double Remainder => Items.Sum(item => item.Amount);
    }
}
