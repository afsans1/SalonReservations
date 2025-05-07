﻿using ReactiveUI;

using code;
namespace SchedulingApp.ViewModels;
public partial class MainWindowViewModel : ViewModelBase {
    User? LoggedInUser;
    private ViewModelBase _content;
    public SalonContext SalonContext { get; }

    public ViewModelBase Content {
            get => _content;
            private set => this.RaiseAndSetIfChanged(ref _content, value);
    }

    public MainWindowViewModel() {
        SalonContext = new SalonContext();
        ShowLogin();
    }

    private void ShowLogin(){
        LoginViewModel vm = new LoginViewModel(SalonContext);
        vm.Login.Subscribe(x => {PrepareMainPage(vm.LoginUser());});
        vm.Register.Subscribe(x => {PrepareMainPage(vm.RegisterUser());});
        Content = vm;
    }
    public void PrepareMainPage(User u){
        LoggedInUser = u;
    }



}