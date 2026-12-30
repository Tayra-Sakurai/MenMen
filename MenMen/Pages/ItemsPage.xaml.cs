// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Purirun.Messages;
using Purirun.ML;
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
    public sealed partial class ItemsPage : Page, IRecipient<ItemInvokedMessage>
    {
        private ItemsViewModel? viewModel;

        public ItemsPage()
        {
            InitializeComponent();

            SuperSelectorBar.SelectionChanged += SuperSelectorBar_SelectionChanged;
            SuperTable.SelectionChanged += SuperTable_SelectionChanged;
        }

        private void SuperTable_SelectionChanged(Microsoft.UI.Xaml.Controls.Tabular.TableView sender, SelectionChangedEventArgs args)
        {
            viewModel?.Item = sender.SelectedItem as Item;
        }

        private void SuperSelectorBar_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
        {
            SelectorBarItem selectorBarItem = sender.SelectedItem;

            if (selectorBarItem.Tag is bool tag)
                viewModel?.IsExpense = tag;
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            IDataEntryService dataEntryService = Ioc.Default.GetRequiredService<IDataEntryService>();
            await dataEntryService.InitializeDataFileAsync();

            viewModel = Ioc.Default.GetRequiredService<ItemsViewModel>();
            viewModel.IsExpense = false;
            await viewModel.LoadAsync();

            WeakReferenceMessenger.Default.Register(this);
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            WeakReferenceMessenger.Default.UnregisterAll(this);
            base.OnNavigatedFrom(e);
        }

        public void Receive(ItemInvokedMessage message)
        {
            Frame.Navigate(typeof(ItemPage), message.Value);
        }
    }
}
