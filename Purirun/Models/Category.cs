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
        public bool IsExpense { get; set; } = false;
    }
}
