namespace CommunityToolkitTest;

public partial class App
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new AppShell());
    }

    protected override async void OnStart()
    {
        await Shell.Current.GoToAsync("//HomePage");
    }
}