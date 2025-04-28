using RabberJackies.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RabberJackies.ViewModels;

public partial class LoginViewModel : ViewModelBase {
    [ObservableProperty]
    private string? _username;

    [ObservableProperty]
    private string? _password;

    

    public LoginViewModel(){}

    public LoginViewModel(Logger info){
        Username = info.username;
        Password = info.password;
    }

    
}