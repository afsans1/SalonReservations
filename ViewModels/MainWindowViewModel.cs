using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RabberJackies.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public LoginViewModel info { get; } = new LoginViewModel();
}