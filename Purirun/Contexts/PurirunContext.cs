// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Purirun.Converters;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Contexts
{
    public partial class PurirunContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<FinancialStatus> FinancialStatuses { get; set; }
        public DbSet<Item> Items { get; set; }

        public PurirunContext(DbContextOptions<PurirunContext> options) : base(options) { }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder
                .Properties<float[]>()
                .HaveConversion<VectorConverter>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>();
            modelBuilder.Entity<FinancialStatus>();
            modelBuilder.Entity<Item>();
        }
    }
}
