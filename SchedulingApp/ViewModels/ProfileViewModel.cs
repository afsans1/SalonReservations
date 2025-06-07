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
       public AppointmentManager Am { get; set; }
        private User _currentLoggedUser;
        private string _appointment;

        private bool _enable = false;
        public ReactiveCommand<Unit, Unit> changePassword { get; }

        public ReactiveCommand<Unit, Unit> deleteUser { get; }
        public ReactiveCommand<Unit, BookedAppointment> GetBookedAppointmentCommand { get; }

        public ReactiveCommand<Unit, Unit> removeAppointment { get; }

        public string Appointment {
            get => _appointment;
            set
            {
                this.RaiseAndSetIfChanged(ref _appointment, value);
                if (_appointment.Equals("You have no appointment scheduled!") | _appointment.Equals("No appointment currently booked"))
                {
                    Enabled = false;
                }
                else
                {
                    Enabled = true;
                }
            }
        }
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
        
        public bool Enabled
        {
            get => _enable;
            set => this.RaiseAndSetIfChanged(ref _enable, value);
        }

        public ProfileViewModel(UserManager userManager, User currentUser)
        {
            CurrentLoggedUser = currentUser;
            Username = CurrentLoggedUser.Username;
            Password = CurrentLoggedUser.Password;
            _userManager = userManager;
            Am = new AppointmentManager();

            if (CurrentLoggedUser is Client)
            {
                Client client = (Client)CurrentLoggedUser;
                client.BookedAppointment = _userManager.db.BookedAppointment
                    .FirstOrDefault(a => a.ClientId == client.ID);

                Appointment = client.ShowCalendar();
            }



            changePassword = ReactiveCommand.Create(() =>
            {
                if (CurrentLoggedUser is Client)
                {
                    Client client = (Client)CurrentLoggedUser;
                    ChangePassword(client, Password);
                }
            });
            deleteUser = ReactiveCommand.Create(() => { DeleteUser(); });
            removeAppointment = ReactiveCommand.Create(() => { RemoveAppointment(); });
        }

        public void ChangePassword(Client CurrentLoggedUser, String newPassword) {
            _userManager.ChangePassword(CurrentLoggedUser, newPassword);
        }

        public void DeleteUser() {
            _userManager.DeleteUser(CurrentLoggedUser);
        }

        public void RemoveAppointment() {
            if (CurrentLoggedUser is Client client) {
                Am.ClientCancelAppointment(client);
                Appointment = "No appointment currently booked";
            }
        }
    }
}