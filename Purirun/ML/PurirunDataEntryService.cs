// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Purirun.Configs;
using Purirun.Contexts;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Purirun.ML
{
    public class PurirunDataEntryService : IDataEntryService
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory;
        private readonly IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator;
        private PurirunConfig? config;

        public PurirunDataEntryService(IDbContextFactory<PurirunContext> dbContextFactory, IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
        {
            this.dbContextFactory = dbContextFactory;
            this.embeddingGenerator = embeddingGenerator;
        }

        private async Task<PurirunConfig> ReadConfigFile()
        {
            if (!File.Exists(PathsConfig.ConfigFilePath))
                return new();

            await using FileStream fileStream = File.OpenRead(PathsConfig.ConfigFilePath);
            return await JsonSerializer.DeserializeAsync<PurirunConfig>(fileStream) ?? new();
        }

        private async Task UpdateConfigAction()
        {
            config ??= await ReadConfigFile();

            using PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync();
            IEnumerable<int> newIds =
                purirunContext.Categories
                    .Where(ctg => !config.Classes.Contains(ctg.Id))
                    .Select(ctg => ctg.Id);
            config.Classes = [.. config.Classes.Concat(newIds)];
            config.NumCategories = config.Classes.Count();
            await using FileStream fileStream = File.Open(PathsConfig.ConfigFilePath, FileMode.OpenOrCreate);
            await JsonSerializer.SerializeAsync(fileStream, config);
        }

        public async Task UpdateConfigAsync(CancellationToken cancellationToken = default)
        {
            await UpdateConfigAction().WaitAsync(cancellationToken);
        }

        private async Task AddBatchAction(int category, string data)
        {
            ReadOnlyMemory<float> vector = await embeddingGenerator.GenerateVectorAsync(data);
            ItemCategory itemCategory = new()
            {
                Category = category,
                Item = vector.ToArray(),
            };
            await using FileStream fileStream = File.Open(PathsConfig.DataFilePath, FileMode.Append);
            await JsonSerializer.SerializeAsync(fileStream, itemCategory);
            byte[] newLine = Encoding.UTF8.GetBytes("\r\n");
            await fileStream.WriteAsync(newLine);
        }

        public async Task AddBatchAsync(int category, string data, CancellationToken cancellationToken = default)
        {
            await AddBatchAction(category, data).WaitAsync(cancellationToken);
        }

        public async Task InitializeDataFileAsync()
        {
            await UpdateConfigAsync();

            if (!File.Exists(PathsConfig.DataFilePath) && !File.Exists(PathsConfig.TorchFilePath))
            {
                using PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync();
                List<ItemCategory> itemCategories = [];
                await foreach (
                    Item item in
                    purirunContext.Items)
                    itemCategories.Add(new()
                    {
                        Category = item.CategoryId,
                        Item = item.Vector,
                    });
                IEnumerable<string> lines = itemCategories.Select(x => JsonSerializer.Serialize(x));

                await File.AppendAllLinesAsync(
                    PathsConfig.DataFilePath,
                    lines);
            }
        }
    }
}
