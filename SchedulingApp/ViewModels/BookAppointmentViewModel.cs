using code;
using ReactiveUI;
using System.Reactive;
using System.Collections.Generic;
namespace SchedulingApp.ViewModels {
    public partial class BookAppointmentViewModel : ViewModelBase {
        private int _day;
        private int _month;
        private int _year;
        private int _hour;
        private Client _client;
        private Esthetician _esthetician;
        private String _detail;
        private User _currentLoggedUser;
        private SalonContext _db;
        
        private AppointmentManager _am;

        public List<Esthetician> AvailableEstheticians { get; } = new List<Esthetician>();


        public int Day {
            get => _day;
            set => this.RaiseAndSetIfChanged(ref _day, value);
        }
        public int Month {
            get => _month;
            set => this.RaiseAndSetIfChanged(ref _month, value);
        }
        public int Year {
            get => _year;
            set => this.RaiseAndSetIfChanged(ref _year, value);
        }

        public int Hour {
            get => _hour;
            set => this.RaiseAndSetIfChanged(ref _hour, value);
        }

        public Client Client {
            get => _client;
            set => this.RaiseAndSetIfChanged(ref _client, value);
        }

        public Esthetician Esthetician {
            get => _esthetician;
            set => this.RaiseAndSetIfChanged(ref _esthetician, value);
        }

        public String Detail {
            get => _detail;
            set => this.RaiseAndSetIfChanged(ref _detail, value);
        }

        public User CurrentLoggedUser {
            get => _currentLoggedUser;
            set => this.RaiseAndSetIfChanged(ref _currentLoggedUser, value);
        }

        public SalonContext Db {
            get => _db;
            set => this.RaiseAndSetIfChanged(ref _db, value);
        }

        public AppointmentManager Am {
            get => _am;
            set => this.RaiseAndSetIfChanged(ref _am, value);
        }
        public ReactiveCommand<Unit, BookedAppointment> GetBookedAppointmentCommand { get; }

        public ReactiveCommand<BookedAppointment, Unit> AddAppointmentCommand { get; }
        public ReactiveCommand<BookedAppointment, Unit> RemoveAppointmentCommand { get; }

        public BookAppointmentViewModel(){}

        public BookAppointmentViewModel(BookedAppointment bookedAppointment,UserManager userManager){
            Day = bookedAppointment.Day;
            Month = bookedAppointment.Month; 
            Year = bookedAppointment.Year;
            Hour = bookedAppointment.Hour;
            Esthetician = bookedAppointment.Esthetician;
            Detail = bookedAppointment.Detail;
            CurrentLoggedUser = userManager.currentLoggedUser;
            AvailableEstheticians = userManager.db.Esthetician.ToList();

            Am = new AppointmentManager();

            GetBookedAppointmentCommand = ReactiveCommand.Create<BookedAppointment>(GetBookedAppointment);
            AddAppointmentCommand = ReactiveCommand.Create<BookedAppointment>(AddAppointment);
            RemoveAppointmentCommand = ReactiveCommand.Create<BookedAppointment>(RemoveAppointment);
        }

        public BookedAppointment GetBookedAppointment(){
            return new BookedAppointment(){
                Day = Day,
                Month = Month, 
                Year = Year,
                Hour = Hour,
                Client = Client,
                Esthetician = Esthetician,
                Detail = Detail
            };
        }

       
        public void AddAppointment(BookedAppointment bookedAppointment){
            if(Am.VerifyNoConflict(bookedAppointment)){
                Am.ScheduleAppointment(bookedAppointment);
            }
        }

        
        public void RemoveAppointment(BookedAppointment bookedAppointment){
            if(CurrentLoggedUser == Client){
                Am.ClientCancelAppointment(Client);
            }else{
                Am.EmployeeCancelAppointment(Day, Month, Year, Hour, Esthetician);
            }
        }

        

    }

}