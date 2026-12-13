// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Purirun.Contexts;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.ML
{
    public class PurirunMachineLearningService<TCategory, TData> : IMachineLearningService<TCategory, TData>
        where TCategory : ModelBase
        where TData : ModelBase
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory;
    }
}
