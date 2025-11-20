using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkitTest.Common.Messengers;
using CommunityToolkitTest.ViewModels;

namespace CommunityToolkitTest.Views;

public partial class HomePage
{
    public HomePage()
    {
        InitializeComponent();
        BindingContext = new HomeViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        WeakReferenceMessenger.Default.Send(new LoadHomePageMessenger());
    }
}