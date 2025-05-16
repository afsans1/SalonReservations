﻿﻿﻿using ReactiveUI;
using code;
using System.Reactive;
using Avalonia.Controls.Platform;
using Microsoft.Extensions.DependencyModel.Resolution;
namespace SchedulingApp.ViewModels;
public partial class MainWindowViewModel : ViewModelBase {
    User? User{get;set;}
    Client Client;
    private ViewModelBase _content;
    public SalonContext SalonContext { get; }
    public UserManager UserManager { get; }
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

    private void BookAppointment(){
        BookedAppointment ba = new BookedAppointment();
        bvm = new BookAppointmentViewModel(ba, UserManager);
        // bvm.GetBookedAppointmentCommand.Subscribe(x=> {PrepareMainPage(bvm.AddAppointment(bvm.bookedAppointment));});

    }
    public void PrepareMainPage(User user){
        User = user;
        BookedAppointment ba = new BookedAppointment();
        bvm = new BookAppointmentViewModel(ba, UserManager);
        Content = bvm;
    }

    private void ShowUserAppointment() {
        DisplayAppointment(bvm.GetBookedAppointment());
    }
    private void DisplayAppointment(BookedAppointment appointment) {
        bvm = new BookAppointmentViewModel(appointment, UserManager);
        // Content = bvm;  //needs to be using ReactiveUI
    }


}