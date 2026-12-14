// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.ML;
using Purirun.Configs;
using Purirun.Contexts;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Purirun.ML
{
    public class PurirunMachineLearningService : IMachineLearningService<Category, Item>
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory;
        private readonly PredictionEnginePool<OnnxInput, OnnxOutput> predictionEnginePool;
        private PurirunConfig? config;

        public PurirunMachineLearningService(IDbContextFactory<PurirunContext> dbContextFactory, PredictionEnginePool<OnnxInput, OnnxOutput> predictionEnginePool)
        {
            this.dbContextFactory = dbContextFactory;
            this.predictionEnginePool = predictionEnginePool;
        }

        private async Task LoadConfigAsync()
        {
            await using Stream stream = File.Open(PathsConfig.ConfigFilePath, FileMode.Open);
            config = await JsonSerializer.DeserializeAsync<PurirunConfig>(stream);
        }

        public Task<Category> PredictAsync(Item data, CancellationToken cancellationToken = default)
        {
            return GetCategoryAsync(data).WaitAsync(cancellationToken);
        }

        public async Task AddBatchAsync(Category category, Item data, CancellationToken cancellationToken = default)
        {
            await using Stream stream = File.Open(PathsConfig.DataFilePath, FileMode.Append);
            ItemCategory itemCategory = new()
            {
                Category = category.Id,
                Item = data.Vector,
            };
            await JsonSerializer.SerializeAsync(stream, itemCategory);
            byte[] newLine = Encoding.UTF8.GetBytes("\r\n");
            await stream.WriteAsync(newLine, 0, newLine.Length);
        }

        private async Task<Category> GetCategoryAsync(Item data)
        {
            using PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync();
            OnnxInput inputWrapper = new()
            {
                Vector = data.Vector,
            };
            OnnxOutput output = predictionEnginePool.Predict("model", inputWrapper);

            if (config is null)
                await LoadConfigAsync();

            float[] softmax = Softmax(output.Logit);
            int rank1Class = softmax.IndexOf(softmax.Max());

            if (config is not null && rank1Class >= 0)
            {
                int categoryId = config.Categories[rank1Class];

                return await purirunContext.Set<Category>().FindAsync(categoryId) ?? throw new InvalidOperationException("No matching category has been found.");
            }

            throw new InvalidOperationException("No valid value was found.");
        }

        private static float[] Softmax(float[] logit)
        {
            float maxValue = logit.Max();
            float[] exps = [.. logit.Select(x => MathF.Exp(x - maxValue))];

            float sumExps = exps.Sum();
            float[] softmax = [.. exps.Select(x => x / sumExps)];

            return softmax;
        }
    }
}
