using ReactiveUI;
using System.Reactive;

using code;
namespace SchedulingApp.ViewModels {
    public class ProfileViewModel : ViewModelBase {
        public string _username;
        public string _password;
        public string _firstName;
        public string _lastName;
        private UserManager _userManager;

        private UserManager _appointmentManager;
        private User _currentLoggedUser;
        public ReactiveCommand<Unit, Unit> changePassword { get; }

        public ReactiveCommand<Unit, Unit> deleteUser { get; }
        public ReactiveCommand<Unit, BookedAppointment> GetBookedAppointmentCommand { get; }


        public string Username {
            get => _username;
            set => this.RaiseAndSetIfChanged(ref _username, value);
        }
        public string Password {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }
        public string FirstName {
            get => _firstName;
            set => this.RaiseAndSetIfChanged(ref _firstName, value);
        }

        public string LastName {
            get => _lastName;
            set => this.RaiseAndSetIfChanged(ref _lastName, value);
        }
        public User CurrentLoggedUser {
            get => _currentLoggedUser;
            set => this.RaiseAndSetIfChanged(ref _currentLoggedUser, value);
        }



        public ProfileViewModel(UserManager userManager) {
            var loginEnabled = this.WhenAnyValue(
                x => x.Username,
                x => !string.IsNullOrWhiteSpace(x));

            _userManager = userManager;
            // GetBookedAppointmentCommand = ReactiveCommand.Create<BookedAppointment>(GetBookedAppointment);
            changePassword = ReactiveCommand.Create(() => { });
            deleteUser = ReactiveCommand.Create(() => { });
        }

        public void ChangePassword(Client CurrentLoggedUser, String newPassword) {
            _userManager.ChangePassword(CurrentLoggedUser, newPassword);
        }


        public void DeleteUser() {
            _userManager.DeleteUser(CurrentLoggedUser);
        }

        // public BookedAppointment GetBookedAppointment(AppointmentManager am){
        //     return new BookedAppointment(){
        //         Day = Day,
        //         Month = Month, 
        //         Year = Year,
        //         Hour = Hour,
        //         Client = Client,
        //         Esthetician = Esthetician,
        //         Detail = Detail
        //     };
        // }


    }

}