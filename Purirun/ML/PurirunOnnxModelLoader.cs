// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.Extensions.ML;
using Microsoft.Extensions.Primitives;
using Microsoft.ML;
using Microsoft.ML.Transforms.Onnx;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.ML
{
    public class PurirunOnnxModelLoader : ModelLoader
    {
        private readonly MLContext mLContext;
        private readonly string modelName;
        private readonly ITransformer _model;
        private ModelReloadToken? reloadToken;
        
        public PurirunOnnxModelLoader(MLContext mLContext, string filePath, string modelName)
        {
            this.mLContext = mLContext;
            this.modelName = modelName;

            OnnxScoringEstimator pipeline = mLContext.Transforms.ApplyOnnxModel(
                modelFile: filePath,
                outputColumnNames: new string[] { "output" },
                inputColumnNames: new string[] { "input" });

            IDataView emptyData = mLContext.Data.LoadFromEnumerable<OnnxInput>(Array.Empty<OnnxInput>());
            _model = pipeline.Fit(emptyData);
        }

        public override ITransformer GetModel() => _model;

        public override IChangeToken GetReloadToken()
        {
            if (reloadToken == null)
                throw new InvalidOperationException();
            return reloadToken;
        }
    }
}
