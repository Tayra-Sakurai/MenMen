// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.ML;
using Purirun.ML;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Extensions
{
    public static class PredictionEnginePoolBuilderExtensions
    {
        public static PredictionEnginePoolBuilder<TData, TPrediction> FromOnnxFile<TData, TPrediction>(
            this PredictionEnginePoolBuilder<TData, TPrediction> builder,
            string filePath,
            string[] outputColumnNames,
            string[] inputColumnNames)
            where TData : class
            where TPrediction : class, new()
        {
            return builder.FromOnnxFile(string.Empty, filePath, outputColumnNames, inputColumnNames);
        }

        public static PredictionEnginePoolBuilder<TData, TPrediction> FromOnnxFile<TData, TPrediction>(
            this PredictionEnginePoolBuilder<TData, TPrediction> builder,
            string modelName,
            string filePath,
            string[] outputColumnNames,
            string[] inputColumnNames)
            where TData : class
            where TPrediction : class, new()
        {
            builder.Services.AddTransient<OnnxModelLoader, OnnxModelLoader>();
            builder.Services.AddOptions<PredictionEnginePoolOptions<TData, TPrediction>>(modelName)
                .Configure<OnnxModelLoader>((options, loader) =>
                {
                    loader.Start<TData, TPrediction>(filePath, outputColumnNames, inputColumnNames);
                    options.ModelLoader = loader;
                });

            return builder;
        }
    }
}
