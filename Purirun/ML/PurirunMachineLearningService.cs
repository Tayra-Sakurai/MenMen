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
    public class PurirunMachineLearningService : IMachineLearningService<int, Item>
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory;
        private readonly PredictionEnginePool<OnnxInput, OnnxOutput> predictionEnginePool;
        private PurirunConfig? config;

        public PurirunMachineLearningService(IDbContextFactory<PurirunContext> dbContextFactory, PredictionEnginePool<OnnxInput, OnnxOutput> predictionEnginePool)
        {
            this.dbContextFactory = dbContextFactory;
            this.predictionEnginePool = predictionEnginePool;
        }

        private void LoadConfig()
        {
            if (File.Exists(PathsConfig.ConfigFilePath))
            {
                using FileStream fileStream = File.OpenRead(PathsConfig.ConfigFilePath);
                config = JsonSerializer.Deserialize<PurirunConfig>(fileStream);
                return;
            }
            using FileStream fileStream1 = File.Create(PathsConfig.ConfigFilePath);
            config = new();
            JsonSerializer.Serialize(fileStream1, config);
        }

        public IList<int> Predict(Item data)
        {
            if (config == null)
                LoadConfig();

            OnnxOutput prediction = predictionEnginePool.Predict(new()
            {
                Vector = data.Vector,
            });
            float[] softmax = Softmax(prediction.Logit);

            return config!.Classes
                .Zip(softmax)
                .OrderBy(((int Category, float Probability) pair) => pair.Probability)
                .Select(((int ctg, float prob) pair) => pair.ctg)
                .ToList();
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
