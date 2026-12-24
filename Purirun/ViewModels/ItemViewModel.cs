// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Purirun.Contexts;
using Purirun.DataAnnotations;
using Purirun.Expressions;
using Purirun.Messages;
using Purirun.ML;
using Purirun.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;

namespace Purirun.ViewModels
{
    public partial class ItemViewModel : ObservableValidator
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory;
        private readonly IMachineLearningService<int, Item>? machineLearningService;
        private readonly IDataEntryService dataEntryService;
        private readonly IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator;

        private Item item;

        public ItemViewModel(IDbContextFactory<PurirunContext> dbContextFactory, IDataEntryService dataEntryService, IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, IMachineLearningService<int, Item> machineLearningService)
            : this(dbContextFactory, embeddingGenerator, dataEntryService)
        {
            this.machineLearningService = machineLearningService;
        }

        public ItemViewModel(IDbContextFactory<PurirunContext> dbContextFactory, IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, IDataEntryService dataEntryService)
        {
            this.dbContextFactory = dbContextFactory;
            this.dataEntryService = dataEntryService;
            this.embeddingGenerator = embeddingGenerator;

            item = new();
            ErrorsChanged += ItemViewModel_ErrorsChanged;
            PropertyChanged += ItemViewModel_PropertyChanged;
        }

        private void ItemViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Name))
                Suggest();
        }

        private void ItemViewModel_ErrorsChanged(object? sender, System.ComponentModel.DataErrorsChangedEventArgs e)
        {
            SaveCommand.NotifyCanExecuteChanged();
        }

        public ObservableCollection<Category> Categories { get; } = [];
        public ObservableCollection<FinancialStatus> PaymentMethods { get; } = [];

        [Required]
        public Category? Category
        {
            get => Categories.FirstOrDefault(c => c.Id == item.CategoryId);
            set
            {
                ValidateProperty(value);

                if (value is null &&
                    item.CategoryId != default)
                {
                    item.CategoryId = default;
                    OnPropertyChanged();
                }

                if (value is not null &&
                    item.CategoryId != value.Id)
                {
                    item.CategoryId = value.Id;
                    OnPropertyChanged();
                }
            }
        }

        [Required]
        public FinancialStatus? PaymentMethod
        {
            get => PaymentMethods.FirstOrDefault(pm => pm.Id == item.PaymentMethodId);
            set
            {
                ValidateProperty(value);

                if (value is null && item.PaymentMethodId != default)
                {
                    item.PaymentMethodId = default;
                    OnPropertyChanged();
                }

                if (value is not null && item.PaymentMethodId != value.Id)
                {
                    item.PaymentMethodId = value.Id;
                    OnPropertyChanged();
                }
            }
        }

        [Required]
        public string Name
        {
            get => item.Name;
            set => SetProperty(item.Name, value, item, (m, v) => m.Name = v, true);
        }

        [Range(0d, double.MaxValue)]
        public double Amount
        {
            get => item.PositiveAmount;
            set
            {
                ValidateProperty(value);

                if (value < 0)
                {
                    item.Amount = 0;
                    OnPropertyChanged();
                }

                if (value != item.PositiveAmount)
                {
                    item.Amount = item.IsExpense ? -value : value;
                    OnPropertyChanged();
                }
            }
        }

        [DatePast(nameof(Time))]
        public DateTimeOffset? Date
        {
            get => item.DateTime.Date;
            set
            {
                ValidateProperty(value);

                if (value is DateTimeOffset dateTimeOffset)
                    SetDate(item.DateTime, dateTimeOffset, item, i => i.DateTime);

                ValidateProperty(Time, nameof(Time));
            }
        }

        [TimePast(nameof(Date))]
        public TimeSpan? Time
        {
            get => item.DateTime.TimeOfDay;
            set
            {
                ValidateProperty(value);

                if (value is TimeSpan timeOfDay)
                    SetTime(item.DateTime, timeOfDay, item, i => i.DateTime);

                ValidateProperty(Date, nameof(Date));
            }
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        private async Task LoadAsync()
        {
            Categories.Clear();
            PaymentMethods.Clear();

            using PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync();

            await foreach (
                Category category in
                purirunContext.Categories
                .Where(c => c.IsExpense == item.IsExpense)
                .AsNoTracking()
                .AsAsyncEnumerable())
                Categories.Add(category);

            await foreach (
                FinancialStatus financialStatus in
                purirunContext.FinancialStatuses
                .AsNoTracking()
                .AsAsyncEnumerable())
                PaymentMethods.Add(financialStatus);
        }

        public async Task InitializeObjectsAsync(Item item)
        {
            this.item = item;

            await LoadAsync();

            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Amount));
            OnPropertyChanged(nameof(PaymentMethod));
            OnPropertyChanged(nameof(Category));
            OnPropertyChanged(nameof(Date));
            OnPropertyChanged(nameof(Time));

            ValidateAllProperties();
        }

        [RelayCommand]
        private void Suggest()
        {
            if (machineLearningService is null)
                return;

            Category[] categories = [.. Categories];
            Categories.Clear();

            IList<int> ids = machineLearningService.Predict(item);
            IEnumerable<Category> categories1 = ids
                .Select(i => categories.FirstOrDefault(c => c.Id == i))
                .OfType<Category>();

            foreach (Category category in categories1)
                Categories.Add(category);

            IEnumerable<Category> categories2 = categories.Except(categories1);

            foreach (Category category in categories2)
                Categories.Add(category);
        }

        [RelayCommand(AllowConcurrentExecutions = false, CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            if (HasErrors)
                return;

            ReadOnlyMemory<float> readOnlyMemory = await embeddingGenerator.GenerateVectorAsync(Name);
            await dataEntryService.AddBatchAsync(item.CategoryId, Name);
            await dataEntryService.UpdateConfigAsync();
            item.Vector = readOnlyMemory.ToArray();

            using (PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync())
            {
                item.Category = null;
                item.PaymentMethod = null;

                purirunContext.Update(item);
                await purirunContext.SaveChangesAsync();
            }

            WeakReferenceMessenger.Default.Send(new ItemUpdatedMessage(item));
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
                item.Category = null;
                item.PaymentMethod = null;

                purirunContext.Remove(item);
                await purirunContext.SaveChangesAsync();
            }

            WeakReferenceMessenger.Default.Send(new ItemUpdatedMessage(item));
        }

        private bool SetDate<T>(
            DateTime oldValue,
            DateTimeOffset newValue,
            T item,
            Expression<Func<T, DateTime>> selector,
            [CallerMemberName] string? propertyName = null)
            where T : class
        {
            if (oldValue.Date == newValue.Date)
                return false;

            TimeSpan time = oldValue.TimeOfDay;

            DateTime newDateTime = newValue.LocalDateTime.Date.Add(time);
            ExpressionExtractor.SetByExpression(selector, item, newDateTime);

            OnPropertyChanged(propertyName);

            return true;
        }

        private bool SetTime<T>(
            DateTime oldValue,
            TimeSpan newTime,
            T item,
            Expression<Func<T, DateTime>> selector,
            [CallerMemberName] string? propertyName = null)
        {
            if (oldValue.TimeOfDay == newTime)
                return false;

            DateTime newValue = oldValue.Date;
            newValue += newTime;

            ExpressionExtractor.SetByExpression(selector, item, newValue);

            OnPropertyChanged(propertyName);

            return true;
        }
    }
}
