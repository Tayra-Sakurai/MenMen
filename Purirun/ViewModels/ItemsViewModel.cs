// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using Purirun.Contexts;
using Purirun.Messages;
using Purirun.ML;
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
                if (SetProperty(ref field, value))
                    LoadAsync().GetAwaiter().GetResult();
            }
        }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(FilterCommand))]
        public partial FinancialStatus? FinancialStatus { get; set; }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(FilterCommand))]
        public partial Category? Category { get; set; }

        public ObservableCollection<Item> Items { get; } = [];
        public ObservableCollection<Category> Categories { get; } = [];
        public ObservableCollection<FinancialStatus> FinancialStatuses { get; } = [];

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
            FinancialStatuses.Clear();
            Categories.Clear();

            await foreach (
                Item item in
                purirunContext.Items
                .Include(i => i.PaymentMethod)
                .Include(i => i.Category)
                .Where(i => i.Category!.IsExpense == IsExpense)
                .OrderByDescending(i => i.DateTime)
                .AsNoTracking()
                .AsAsyncEnumerable())
            {
                item.IsExpense = IsExpense;
                Items.Add(item);
            }

            await foreach (
                Category category in
                purirunContext.Categories
                .Where(c => c.IsExpense == IsExpense)
                .AsAsyncEnumerable())
                Categories.Add(category);

            await foreach (
                FinancialStatus financialStatus in
                purirunContext.FinancialStatuses)
                FinancialStatuses.Add(financialStatus);

            Item = null;
            Category = null;
            FinancialStatus = null;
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

        [RelayCommand(AllowConcurrentExecutions = false, CanExecute = nameof(CanFilter))]
        private async Task FilterAsync()
        {
            if (Category is null && FinancialStatus is null)
                return;

            Category? category = Category;
            FinancialStatus? financialStatus = FinancialStatus;

            await LoadAsync();

            Item[] items =
                Items
                    .Where(i => category is null || category.Id == i.CategoryId)
                    .Where(item => financialStatus is null || financialStatus.Id == item.PaymentMethodId)
                    .ToArray();

            Items.Clear();

            foreach (Item item in items)
                Items.Add(item);
        }

        private bool CanFilter()
        {
            return Category is not null || FinancialStatus is not null;
        }
    }
}
