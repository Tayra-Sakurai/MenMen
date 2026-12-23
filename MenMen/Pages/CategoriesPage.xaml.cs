// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.DependencyInjection;
using MenMen.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Controls.Tabular;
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
using Windows.Media.Playback;
using Windows.Storage;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MenMen.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class CategoriesPage : Page
    {
        private CategoriesViewModel? viewModel;
        private CategoryViewModel? categoryViewModel;
        private TableViewSource? tableViewSource;
        private MediaPlayer? mediaPlayer;

        public CategoriesPage()
        {
            InitializeComponent();

            SuperSelector.SelectionChanged += SuperSelector_SelectionChanged;
            SpecialTableView.SelectionChanged += SpecialTableView_SelectionChanged;
        }

        private void SpecialTableView_SelectionChanged(Microsoft.UI.Xaml.Controls.Tabular.TableView sender, SelectionChangedEventArgs args)
        {
            viewModel?.Category = sender.SelectedItem as Category;
        }

        private void SuperSelector_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
        {
            SelectorBarItem selectedItem = sender.SelectedItem;

            if (selectedItem.Tag is string tag)
            {
                if (tag == "Expense")
                    viewModel?.IsExpense = true;
                else
                    viewModel?.IsExpense = false;

                return;
            }

            viewModel?.IsExpense = false;
        }

        protected async override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            viewModel = Ioc.Default.GetRequiredService<CategoriesViewModel>();
            viewModel.IsActive = true;
            viewModel.IsExpense = false;
            await viewModel.LoadAsync();

            tableViewSource = TableViewSource.From(viewModel.Categories);
            tableViewSource.ParentBy(
                ctg => ((Category)ctg).Id,
                ctg => ((Category)ctg).ParentId);

            categoryViewModel = Ioc.Default.GetRequiredService<CategoryViewModel>();
            categoryViewModel.IsActive = true;
            categoryViewModel.LoadExistingValue(new() { IsExpense = false });
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);

            viewModel?.IsActive = false;
            categoryViewModel?.IsActive = false;
        }
    }
}
