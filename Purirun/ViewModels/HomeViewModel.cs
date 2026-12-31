// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Purirun.Contexts;
using Purirun.ML;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.ViewModels
{
    public partial class HomeViewModel(
        IDbContextFactory<PurirunContext> dbContextFactory,
        IDataEntryService dataEntryService)
        : ObservableObject
    {
        private readonly IDbContextFactory<PurirunContext> dbContextFactory = dbContextFactory;
        private readonly IDataEntryService dataEntryService = dataEntryService;

        [ObservableProperty]
        public partial double[] ExpensesPerWeek { get; set; } = Array.Empty<double>();

        [ObservableProperty]
        public partial double[] IncomesPerWeek { get; set; } = Array.Empty<double>();

        [ObservableProperty]
        public partial DateTimeOffset[] Weeks { get; set; } = Array.Empty<DateTimeOffset>();


        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            await dataEntryService.InitializeDataFileAsync();
            using PurirunContext purirunContext = await dbContextFactory.CreateDbContextAsync();

            DateTimeOffset now = DateTimeOffset.Now;
            int dayOfWeekToday = (int)now.DayOfWeek;
            TimeSpan back = TimeSpan.FromDays(dayOfWeekToday).Add(now.TimeOfDay);
            DateTimeOffset lastSunday = now - back;
            DateTimeOffset sunday = lastSunday;
            DateTimeOffset endOfWeek = lastSunday.AddDays(6);
            List<DateTimeOffset> weeks = [];
            TimeSpan oneWeekSpan = TimeSpan.FromDays(7);

            List<double> incomes = [];
            List<double> expenses = [];

            while (endOfWeek >= now.AddYears(-1))
            {
                weeks.Add(sunday);

                double income = purirunContext.Items
                    .Include(x => x.Category)
                    .AsNoTracking()
                    .Where(x => !x.Category!.IsExpense)
                    .AsEnumerable()
                    .Where(x => x.DateTime >= sunday && x.DateTime <= sunday + oneWeekSpan)
                    .Sum(x => x.PositiveAmount);

                double expense = purirunContext.Items
                    .Include(x => x.Category)
                    .AsNoTracking()
                    .Where(x => x.Category!.IsExpense)
                    .AsEnumerable()
                    .Where(x => x.DateTime >= sunday && x.DateTime <= sunday + oneWeekSpan)
                    .Sum(x => x.PositiveAmount);

                incomes.Add(income);
                expenses.Add(expense);

                sunday -= oneWeekSpan;
                endOfWeek -= oneWeekSpan;
            }

            ExpensesPerWeek = [.. expenses];
            IncomesPerWeek = [.. incomes];
            Weeks = [.. weeks];
        }
    }
}
