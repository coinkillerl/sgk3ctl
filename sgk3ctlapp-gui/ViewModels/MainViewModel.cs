using CommunityToolkit.Mvvm.ComponentModel;

namespace sgk3ctlapp_gui.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}