﻿using ReactiveUI;
using code;
using System.Reactive;
using Avalonia.Controls.Platform;
namespace SchedulingApp.ViewModels;
public partial class MainWindowViewModel : ViewModelBase {
    User? User;
    Client Client;
    private ViewModelBase _content;
    public SalonContext SalonContext { get; }
    public UserManager UserManager { get; set;} 
    private BookAppointmentViewModel bvm { get; set;}
    public ViewModelBase Content {
        get => _content;
        private set => this.RaiseAndSetIfChanged(ref _content, value);
    }

    public ReactiveCommand<Unit, Unit> Appointment { get; }

    public MainWindowViewModel() {
        SalonContext = new SalonContext();
        UserManager = new UserManager();

        Appointment = ReactiveCommand.Create(() => ShowUserAppointment());

        ShowLogin();
    }

    private void ShowLogin(){
        LoginViewModel lvm = new LoginViewModel(SalonContext, UserManager);
        lvm.Login.Subscribe(x => {PrepareMainPage(lvm.LoginUser());});
        lvm.Register.Subscribe(x => {PrepareMainPage(lvm.RegisterUser(Client));});
        Content = lvm;
    }
    public void PrepareMainPage(User user){
        User = user;
        ShowUserAppointment();
    }

    private void ShowUserAppointment() {
        var appointment = new BookedAppointment();
        DisplayAppointment(appointment);
    }

    private void DisplayAppointment(BookedAppointment appointment) {
        UserManager = new UserManager(SalonContext);
        bvm = new BookAppointmentViewModel(appointment, UserManager);
        Content = bvm;
    }



}