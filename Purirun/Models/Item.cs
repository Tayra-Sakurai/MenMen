// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Purirun.Models
{
    public class Item : ModelBase
    {
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int PaymentMethodId { get; set; }
        public FinancialStatus? PaymentMethod { get; set; }
        public double Amount { get; set; } = 0d;
        public double PositiveAmount => Math.Abs(Amount);
        public DateTime DateTime { get; set; } = DateTime.Now;

        [NotMapped]
        public bool IsExpense { get; set; } = false;
    }
}
