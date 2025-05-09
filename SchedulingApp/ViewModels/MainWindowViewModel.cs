﻿using ReactiveUI;

using code;
namespace SchedulingApp.ViewModels;
public partial class MainWindowViewModel : ViewModelBase {
    User? User;
    Client NewClient;
    private ViewModelBase _content;
    public SalonContext SalonContext { get; }
    public UserManager UserManager { get; }

    public ViewModelBase Content {
            get => _content;
            private set => this.RaiseAndSetIfChanged(ref _content, value);
    }

    public MainWindowViewModel() {
        SalonContext = new SalonContext();
        UserManager = new UserManager();
        ShowLogin();
    }

    private void ShowLogin(){
        LoginViewModel vm = new LoginViewModel(SalonContext, UserManager);
        vm.Login.Subscribe(x => {PrepareMainPage(vm.LoginUser());});
        vm.Register.Subscribe(x => {PrepareMainPage(vm.RegisterUser(NewClient));});
        Content = vm;
    }
    public void PrepareMainPage(User u){
        User = u;
    }



}