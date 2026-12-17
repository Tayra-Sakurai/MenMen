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
    public partial class ItemsViewModel : ObservableRecipient, IRecipient<IsExpenseChangedMessage>
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(InvokeCommand))]
        public partial Item? Item { get; set; }

        public bool IsExpense
        {
            get => field;
            set
            {
                SetProperty(ref field, value);
                LoadAsync().Wait();
            }
        }

        public ObservableCollection<Item> Items { get; } = [];

        public ItemsViewModel(IDbContextFactory<PurirunContext> dbContextFactory)
            : base()
        {
            this.dbContextFactory = dbContextFactory;
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            using PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync();
            Items.Clear();

            await foreach (
                Item item in
                purirunContext.Items
                .Where(i => IsExpense ? i.Amount <= 0d : i.Amount >= 0d)
                .AsNoTracking()
                .AsAsyncEnumerable())
            {
                item.IsExpense = IsExpense;
                Items.Add(item);
            }

            Item = null;
        }

        [RelayCommand]
        private void Add()
        {
            Item item = new()
            {
                IsExpense = IsExpense,
            };

            WeakReferenceMessenger.Default.Send(new ItemInvokedMessage(item));
        }

        [RelayCommand(CanExecute = nameof(CanInvoke))]
        private void Invoke()
        {
            if (Item is null)
                return;

            WeakReferenceMessenger.Default.Send(new ItemInvokedMessage(Item));
        }

        private bool CanInvoke()
        {
            return Item is not null;
        }

        public void Receive(IsExpenseChangedMessage message)
        {
            IsExpense = message.Value;
        }
    }
}
