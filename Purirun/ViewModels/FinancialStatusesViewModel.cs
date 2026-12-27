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
    public partial class FinancialStatusesViewModel(IDbContextFactory<PurirunContext> dbContextFactory, IDataEntryService dataEntryService) : ObservableRecipient(), IRecipient<FinancialStatusRemovedMessage>, IRecipient<FinancialStatusUpdatedMessage>
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory = dbContextFactory;
        private readonly IDataEntryService dataEntryService = dataEntryService;

        public ObservableCollection<FinancialStatus> FinancialStatuses { get; } = [];

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(InvokeCommand))]
        public partial FinancialStatus? FinancialStatus { get; set; }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            await dataEntryService.InitializeDataFileAsync();

            FinancialStatuses.Clear();
            using PurirunContext context = await dbContextFactory.CreateDbContextAsync();

            await foreach (
                FinancialStatus financialStatus in
                context.FinancialStatuses
                .Include(fs => fs.Items)
                .AsNoTracking()
                .AsAsyncEnumerable())
                FinancialStatuses.Add(financialStatus);
        }

        [RelayCommand(CanExecute = nameof(CanInvoke))]
        private void Invoke()
        {
            if (FinancialStatus == null)
                return;

            WeakReferenceMessenger.Default.Send(new FinancialStatusInvokedMessage(FinancialStatus));
        }

        private bool CanInvoke()
        {
            return FinancialStatus is not null;
        }

        [RelayCommand]
        private static void Add()
        {
            FinancialStatus financialStatus = new();
            WeakReferenceMessenger.Default.Send(new FinancialStatusInvokedMessage(financialStatus));
        }

        public void Receive(FinancialStatusRemovedMessage message)
        {
            FinancialStatuses.Remove(FinancialStatuses.First(fs => fs.Id == message.Value.Id));
        }

        public void Receive(FinancialStatusUpdatedMessage message)
        {
            FinancialStatus? fs = FinancialStatuses.FirstOrDefault(f => f.Id == message.Value.Id);

            if (fs is null)
            {
                FinancialStatuses.Add(message.Value);
                return;
            }

            int fsi = FinancialStatuses.IndexOf(fs);
            FinancialStatuses[fsi] = message.Value;
        }
    }
}
