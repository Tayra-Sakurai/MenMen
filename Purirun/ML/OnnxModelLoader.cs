// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.Extensions.ML;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Microsoft.ML;
using Microsoft.ML.Transforms.Onnx;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.ML
{
    public class OnnxModelLoader : ModelLoader
    {
        private readonly MLContext mlContext;
        private ITransformer? model;
        private ModelReloadToken? token;

        public OnnxModelLoader(IOptions<MLOptions> contextOptions)
        {
            mlContext = contextOptions.Value.MLContext;
        }

        public void Start<TInput, TPrediction>(string filePath, string[] outputColumnNames, string[] inputColumnNames)
            where TInput : class
            where TPrediction : class
        {
            token = new();

            IEstimator<OnnxTransformer> estimator =
                mlContext
                    .Transforms
                    .ApplyOnnxModel(
                        outputColumnNames: outputColumnNames,
                        inputColumnNames: inputColumnNames,
                        filePath);
            IDataView emptyDataView = mlContext.Data.LoadFromEnumerable(Array.Empty<TInput>());
            model = estimator.Fit(emptyDataView);
        }

        public override ITransformer GetModel()
        {
            if (model == null)
                throw new InvalidOperationException("Start must be called before getting model.");

            return model;
        }

        public override IChangeToken GetReloadToken()
        {
            if (token == null)
                throw new InvalidOperationException("Start must be called before getting the reload token.");

            return token;
        }
    }
}
