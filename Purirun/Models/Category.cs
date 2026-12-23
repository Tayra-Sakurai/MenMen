// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Models
{
    public class Category : ModelBase
    {
        public int? ParentId { get; set; }
        public Category? Parent { get; set; }
        public ICollection<Category> Children { get; } = new HashSet<Category>();
        public ICollection<Item> Items { get; } = new HashSet<Item>();
        public bool IsExpense { get; set; } = false;
        public double Budget { get; set; } = 0d;
        public double TotalAmount
        {
            get
            {
                double itemTotal = Items
                    .Where(i => i.DateTime > DateTime.Now.AddMonths(-1))
                    .Sum(i => i.PositiveAmount);

                double childrenTotal = Children.Sum(c => c.TotalAmount);
                return itemTotal + childrenTotal;
            }
        }
    }
}
