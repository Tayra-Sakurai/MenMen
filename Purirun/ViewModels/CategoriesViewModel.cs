// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Purirun.Contexts;
using Purirun.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.ViewModels
{
    public partial class CategoriesViewModel : ObservableRecipient, IRecipient<CategoryUpdatedMessage>
    {
        private readonly IDbContextFactory<PurirunContext> factory;
        private readonly IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator;

    }
}
