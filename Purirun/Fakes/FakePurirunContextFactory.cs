// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Purirun.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Fakes
{
    public class FakePurirunContextFactory : IDesignTimeDbContextFactory<PurirunContext>
    {
        public PurirunContext CreateDbContext(string[] args)
        {
            DbContextOptionsBuilder<PurirunContext> optionsBuilder = new();
            optionsBuilder.UseSqlite("Data Source=Database.sqlite3");

            return new(optionsBuilder.Options);
        }
    }
}
