using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Purirun.ViewModels;
using CommunityToolkit.Mvvm.DependencyInjection;
using Purirun.Models;
using CommunityToolkit.Mvvm.Messaging;
using Purirun.Messages;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MenMen.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ItemPage : Page, IRecipient<ItemUpdatedMessage>
{
    private ItemViewModel? viewModel;

    public ItemPage()
    {
        InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        viewModel = Ioc.Default.GetRequiredService<ItemViewModel>();
        if (e.Parameter is Item item)
            await viewModel.InitializeObjectsAsync(item);

        WeakReferenceMessenger.Default.Register(this);
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        WeakReferenceMessenger.Default.UnregisterAll(this);
        base.OnNavigatedFrom(e);
    }

    public void Receive(ItemUpdatedMessage message)
    {
        if (Frame.CanGoBack)
            Frame.GoBack();
        else
            Frame.Navigate(typeof(ItemsPage));
    }
}
