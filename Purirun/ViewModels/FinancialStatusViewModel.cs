// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Purirun.Contexts;
using Purirun.Messages;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Purirun.ViewModels
{
    [ObservableRecipient]
    public partial class FinancialStatusViewModel : ObservableValidator, IRecipient<FinancialStatusInvokedMessage>
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory;
        private readonly IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator;

        private FinancialStatus financialStatus;

        public FinancialStatusViewModel(IDbContextFactory<PurirunContext> dbContextFactory, IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
        {
            Messenger = WeakReferenceMessenger.Default;
            this.dbContextFactory = dbContextFactory;
            this.embeddingGenerator = embeddingGenerator;

            financialStatus = new();

            ErrorsChanged += FinancialStatusViewModel_ErrorsChanged;
        }

        private void FinancialStatusViewModel_ErrorsChanged(object? sender, System.ComponentModel.DataErrorsChangedEventArgs e)
        {
            SaveCommand.NotifyCanExecuteChanged();
        }

        [Required]
        public string Name
        {
            get => financialStatus.Name;
            set => SetProperty(financialStatus.Name, value, financialStatus, (m, v) => m.Name = v, true);
        }

        [RelayCommand(AllowConcurrentExecutions = false, CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            ReadOnlyMemory<float> vector = await embeddingGenerator.GenerateVectorAsync(Name);
            financialStatus.Vector = vector.ToArray();

            using (PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync())
            {
                financialStatus.Items.Clear();
                purirunContext.Update(financialStatus);

                await purirunContext.SaveChangesAsync();
            }

            WeakReferenceMessenger.Default.Send(new FinancialStatusUpdatedMessage(financialStatus));
        }

        private bool CanSave()
        {
            return !HasErrors;
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        private async Task RemoveAsync()
        {
            using (PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync())
            {
                financialStatus.Items.Clear();
                purirunContext.Remove(financialStatus);

                await purirunContext.SaveChangesAsync();
            }

            WeakReferenceMessenger.Default.Send(new FinancialStatusRemovedMessage(financialStatus));
        }

        public void InitializeForExistingValue(FinancialStatus financialStatus)
        {
            this.financialStatus = financialStatus;

            OnPropertyChanged(nameof(Name));
            ValidateAllProperties();
        }

        public void Receive(FinancialStatusInvokedMessage message)
        {
            InitializeForExistingValue(message.Value);
        }
    }
}
