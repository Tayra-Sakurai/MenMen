// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Purirun.Models;
using Purirun.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MenMen.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class FinancialStatuses : Page
    {
        private FinancialStatusesViewModel? financialStatusesViewModel;
        private FinancialStatusViewModel? financialStatusViewModel;

        public FinancialStatuses()
        {
            InitializeComponent();

            SpecialTable.SelectionChanged += SpecialTable_SelectionChanged;
        }

        private void SpecialTable_SelectionChanged(Microsoft.UI.Xaml.Controls.Tabular.TableView sender, SelectionChangedEventArgs args)
        {
            financialStatusesViewModel?.FinancialStatus = sender.SelectedItem as FinancialStatus;
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);

            financialStatusesViewModel?.IsActive = false;
            financialStatusViewModel?.IsActive = false;
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            financialStatusViewModel = Ioc.Default.GetRequiredService<FinancialStatusViewModel>();
            financialStatusesViewModel = Ioc.Default.GetRequiredService<FinancialStatusesViewModel>();

            financialStatusesViewModel.IsActive = true;
            financialStatusViewModel.IsActive = true;

            await financialStatusesViewModel.LoadAsync();
        }
    }
}
