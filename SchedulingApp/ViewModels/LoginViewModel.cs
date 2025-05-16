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
        private UserManager _userManager;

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
        public User? User { get; private set;}

        public ReactiveCommand<Unit, Unit> Login { get; }

        public ReactiveCommand<Unit, Unit> Register { get; }

        public LoginViewModel(SalonContext context, UserManager userManager) {
            _context = context;
            var loginEnabled = this.WhenAnyValue(
                x => x.Username,
                x => !string.IsNullOrWhiteSpace(x));

            _userManager = userManager;

            Login = ReactiveCommand.Create(() => { }, loginEnabled);
            Register = ReactiveCommand.Create(() => { }, loginEnabled);
        }

        public User RegisterUser(Client newUser) {
            var user = _userManager.SignUp(newUser);
            _userManager.currentLoggedUser = user;
            return this.User = user;
        }


        public User LoginUser() {
            var user = _userManager.Login(Username, Password);
            _userManager.currentLoggedUser = user;
            return this.User = user;
        }


    }

}