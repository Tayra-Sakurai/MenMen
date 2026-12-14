// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Purirun.Configs;
using Purirun.Converters;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Windows.Storage;

namespace Purirun.Contexts
{
    public partial class PurirunContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<FinancialStatus> FinancialStatuses { get; set; }
        public DbSet<Item> Items { get; set; }

        public PurirunContext(DbContextOptions<PurirunContext> options)
            : base(options)
        {
            SavedChanges += PurirunContext_SavedChanges;
        }

        private async void PurirunContext_SavedChanges(object? sender, SavedChangesEventArgs e)
        {
            StorageFile configFile = await StorageFile.GetFileFromPathAsync(PathsConfig.ConfigFilePath);
            string configText = await FileIO.ReadTextAsync(configFile);
            PurirunConfig? config = JsonSerializer.Deserialize<PurirunConfig>(configText);
            if (config != null)
            {
                List<Category> categories = await Categories.ToListAsync();
                List<int> idList = config.Categories.ToList();
                foreach (
                    Category category in
                    categories
                    .Where(c => !config.Categories.Contains(c.Id)))
                    idList.Add(category.Id);
                config.Categories = idList.ToArray();
                config.NumCategories = idList.Count;
            }
            else
            {
                config = new()
                {
                    NumCategories = Categories.Count(),
                    Categories = [.. Categories.Select(c => c.Id)],
                };
            }
            await FileIO.WriteTextAsync(configFile, JsonSerializer.Serialize(config), Windows.Storage.Streams.UnicodeEncoding.Utf8);
        }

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
