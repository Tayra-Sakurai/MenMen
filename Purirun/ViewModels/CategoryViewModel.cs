// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Purirun.Contexts;
using Purirun.Messages;
using Purirun.ML;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Purirun.ViewModels
{
    [ObservableRecipient]
    public partial class CategoryViewModel : ObservableValidator, IRecipient<CategoryInvokedMessage>
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory;
        private readonly IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator;
        private readonly IDataEntryService dataEntryService;
        private Category category;

        public CategoryViewModel(IDbContextFactory<PurirunContext> dbContextFactory, IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, IDataEntryService dataEntryService, IMessenger messenger)
        {
            Messenger = messenger;
            this.dbContextFactory = dbContextFactory;
            this.embeddingGenerator = embeddingGenerator;
            this.dataEntryService = dataEntryService;
            category = new();

            ErrorsChanged += CategoryViewModel_ErrorsChanged;
        }

        private void CategoryViewModel_ErrorsChanged(object? sender, System.ComponentModel.DataErrorsChangedEventArgs e)
        {
            SaveCommand.NotifyCanExecuteChanged();
        }

        public CategoryViewModel(IDbContextFactory<PurirunContext> dbContextFactory, IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, IDataEntryService dataEntryService)
            : this(dbContextFactory, embeddingGenerator, dataEntryService, WeakReferenceMessenger.Default)
        { }

        [Required]
        public string Name
        {
            get => category.Name;
            set => SetProperty(category.Name, value, category, (m, v) => m.Name = v, true);
        }

        [RelayCommand(AllowConcurrentExecutions = false, CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            if (HasErrors)
                return;

            Embedding<float> embedding = await embeddingGenerator.GenerateAsync(Name);
            category.Vector = embedding.Vector.ToArray();

            using (PurirunContext context = await dbContextFactory.CreateDbContextAsync())
            {
                category.Parent = null;
                category.Children.Clear();

                context.Update(category);
                await context.SaveChangesAsync();
            }
            await dataEntryService.UpdateConfigAsync();

            WeakReferenceMessenger.Default.Send(new CategoryUpdatedMessage(category));
        }

        private bool CanSave()
        {
            return !HasErrors;
        }

        public void LoadExistingValue(Category category)
        {
            this.category = category;

            OnPropertyChanged(nameof(Name));
            ValidateAllProperties();
        }

        public void Receive(CategoryInvokedMessage message)
        {
            LoadExistingValue(message.Value);
        }
    }
}
