using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkitTest.Common.Messengers;

namespace CommunityToolkitTest.ViewModels;

public class HomeViewModel : BaseViewModel
{
    public HomeViewModel()
    {
        WeakReferenceMessenger.Default.Register<LoadHomePageMessenger>(this, async (_, _) =>
        {
            await InitializeAsync();
        });
    }

    private async Task InitializeAsync()
    {
        IsLoaded = true;
        IsLoading = false;
    }
}