using ReactiveUI;
using System.Reactive;

using code;
namespace SchedulingApp.ViewModels {
    public class LoginViewModel : ViewModelBase {
        public string _username;
        public string _password;
        public string _firstName;
        public string _lastName;
        private SalonContext _context;

        public string Username {
            get => _username;
            private set => this.RaiseAndSetIfChanged(ref _username, value);
        }
        public string Password {
            get => _password;
            private set => this.RaiseAndSetIfChanged(ref _password, value);
        }
        public string FirstName {
            get => _firstName;
            private set => this.RaiseAndSetIfChanged(ref _firstName, value);
        }

        public string LastName {
            get => _lastName;
            private set => this.RaiseAndSetIfChanged(ref _lastName, value);
        }
        public User? User { get; private set;}

        public ReactiveCommand<Unit, Unit> Login { get; }

        public ReactiveCommand<Unit, Unit> Register { get; }

        public LoginViewModel(SalonContext context) {
            _context = context;
            var loginEnabled = this.WhenAnyValue(
                x => x.Username,
                x => !string.IsNullOrWhiteSpace(x));

            Login = ReactiveCommand.Create(() => { }, loginEnabled);
            Register = ReactiveCommand.Create(() => { }, loginEnabled);
        }

        public User RegisterUser() {
            this.User = new Client(FirstName, LastName, Username, Password, null, 0);
            return this.User;
        }


        public User LoginUser() {
            this.User = new Client(FirstName, LastName, Username, Password, null, 0);
            return this.User;
        }


    }

}