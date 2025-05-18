using ReactiveUI;
using System.Reactive;

using code;
namespace SchedulingApp.ViewModels {
    public class LoginViewModel : ViewModelBase {
        public string _username;
        public string _password;
        public string _firstName;
        public string _lastName;
        private UserManager _userManager;
        private bool _registering;
        private User? _user;
        public bool Registering {
            get => _registering;
            set => this.RaiseAndSetIfChanged(ref _registering, value);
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

        public User? User {
            get => _user;
            private set => this.RaiseAndSetIfChanged(ref _user, value);
        }

        public ReactiveCommand<Unit, User?> Login { get; }
        public ReactiveCommand<Unit, User?> Register { get; }
        public ReactiveCommand<Unit, Unit> ShowRegisterFields { get; }

        public LoginViewModel(UserManager userManager) {
            Registering = false;

            var loginEnabled = this.WhenAnyValue(
                x => x.Username,
                x => x.Password,
                (username, password) => !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password));

            _userManager = userManager;

            Login = ReactiveCommand.Create(() => LoginUser(), loginEnabled);

            Register = ReactiveCommand.Create(() => {
                var newClient = new Client {
                    FirstName = FirstName,
                    LastName = LastName,
                    Username = Username,
                    Password = Password
                };
                return RegisterUser(newClient);
            });
            ShowRegisterFields = ReactiveCommand.Create(() => { Registering = true; });
        }

        public User? RegisterUser(Client newUser) {
            var user = _userManager.SignUp(newUser);    
            _userManager.currentLoggedUser = user;
            return this.User = user;
        }

        public User? LoginUser() {
            var user = _userManager.Login(Username, Password);
            _userManager.currentLoggedUser = user;
            return this.User = user;
        }


    }

}