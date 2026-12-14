// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using Purirun.Contexts;
using Purirun.Messages;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Purirun.ViewModels
{
    public partial class CategoriesViewModel : ObservableRecipient, IRecipient<CategoryUpdatedMessage>
    {
        private readonly IDbContextFactory<PurirunContext> factory;

        public CategoriesViewModel(IDbContextFactory<PurirunContext> factory)
            : base()
        {
            this.factory = factory;
        }

        public ObservableCollection<Category> Categories { get; } = [];

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            using PurirunContext context = await factory.CreateDbContextAsync();

            Categories.Clear();

            await foreach (
                Category category in
                context.Categories
                .Include(c => c.Parent)
                .AsAsyncEnumerable())
                Categories.Add(category);
        }

        public void Receive(CategoryUpdatedMessage message)
        {
            Category? oldValue = Categories.FirstOrDefault(c => c.Id == message.Value.Id);
            if (oldValue != null)
            {
                int index = Categories.IndexOf(oldValue);
                Categories[index] = message.Value;
            }
            else
                Categories.Add(message.Value);
        }
    }
}
