// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(InvokeCommand))]
        public partial Category? Category { get; set; }

        [ObservableProperty]
        public partial bool IsExpense { get; set; } = false;

        partial async void OnIsExpenseChanged(bool value)
        {
            await LoadAsync();
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            using PurirunContext context = await factory.CreateDbContextAsync();

            Categories.Clear();

            await foreach (
                Category category in
                context.Categories
                .Include(c => c.Parent)
                .Where(c => c.IsExpense == IsExpense)
                .AsNoTracking()
                .AsAsyncEnumerable())
                Categories.Add(category);
        }

        [RelayCommand(CanExecute = nameof(CanInvoke))]
        private void Invoke()
        {
            if (Category is null)
                return;

            WeakReferenceMessenger.Default.Send(new CategoryInvokedMessage(Category));
        }

        private bool CanInvoke()
        {
            return Category is not null;
        }

        [RelayCommand]
        private void Add()
        {
            Category category = new()
            {
                IsExpense = IsExpense,
                ParentId = Category?.Id,
            };

            WeakReferenceMessenger.Default.Send(new CategoryInvokedMessage(category));
        }

        public async void Receive(CategoryUpdatedMessage message)
        {
            Category? oldValue = Categories.FirstOrDefault(c => c.Id == message.Value.Id);
            if (oldValue != null)
            {
                int index = Categories.IndexOf(oldValue);
                using (PurirunContext context = await factory.CreateDbContextAsync())
                {
                    EntityEntry<Category> entry = context.Attach(message.Value);
                    await entry.Reference(c => c.Parent)
                        .LoadAsync();
                }
                Categories[index] = message.Value;
            }
            else
                Categories.Add(message.Value);
        }
    }
}
