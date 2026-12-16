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
            if (!File.Exists(PathsConfig.ConfigFilePath))
            {
                await using FileStream fStream = File.Create(PathsConfig.ConfigFilePath);
                config = new();
                await JsonSerializer.SerializeAsync(fStream, config);
                return;
            }
            await using Stream stream = File.Open(PathsConfig.ConfigFilePath, FileMode.Open);
            config = await JsonSerializer.DeserializeAsync<PurirunConfig>(stream);
        }

        public async Task<IList<Category>> PredictAsync(Item data, CancellationToken cancellationToken = default)
        {
            return await GetCategoryAsync(data).WaitAsync(cancellationToken);
        }

        private async Task<List<Category>> GetCategoryAsync(Item data)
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

            IEnumerable<int> values =
                softmax
                    .Zip(config!.Categories)
                    .OrderByDescending(a => a.First)
                    .Select(a => a.Second);

            List<Category> suggestedCategories = [];

            foreach (int cid in values)
            {
                Category? category = await purirunContext.Categories.SingleOrDefaultAsync(c => c.Id == cid);
                if (category is not null)
                    suggestedCategories.Add(category);
            }

            return suggestedCategories;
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
