using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkitTest.Common.Helpers;

namespace CommunityToolkitTest.ViewModels;

public class BaseViewModel : INotifyPropertyChanged
{
    private bool _isLoaded;

    public bool IsLoaded
    {
        get => _isLoaded;
        set => SetProperty(ref _isLoaded, value);
    }

    private bool _isLoading;

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    private bool _isButtonClickable = true;

    public bool IsButtonClickable
    {
        get => _isButtonClickable;
        set => SetProperty(ref _isButtonClickable, value);
    }

    private string _userName;

    public string UserName
    {
        get => _userName;
        set
        {
            var initials = AvatarHelpers.GetInitials(value ?? string.Empty);
            SetProperty(ref _userName, initials);
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void SetProperty<T>(ref T property, T value, [CallerMemberName] string propertyName = null)
    {
        if (property == null || !property.Equals(value))
        {
            property = value;
            RaisePropertyChanged(propertyName);
        }
    }

    private void RaisePropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}