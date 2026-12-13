// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.ML
{
    public interface IMachineLearningService<TClass, TData>
        where TClass : class
        where TData : class
    {
        Task AddBatchAsync(TClass category, TData data, CancellationToken cancellationToken = default);
        Task<TClass> PredictAsync(TData data, CancellationToken cancellationToken = default);
    }
}
