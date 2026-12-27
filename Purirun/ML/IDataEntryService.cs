// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.ML
{
    public interface IDataEntryService
    {
        Task AddBatchAsync(int category, string data, CancellationToken cancellationToken = default);
        Task UpdateConfigAsync(CancellationToken cancellationToken = default);
        Task InitializeDataFileAsync();
    }
}
