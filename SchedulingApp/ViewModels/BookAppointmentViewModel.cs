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

        private DateTime? _selectedDate;
        public DateTime? SelectedDate {
            get => _selectedDate;
            set {
                this.RaiseAndSetIfChanged(ref _selectedDate, value);

                if (value.HasValue) {
                    Day = value.Value.Day;
                    Month = value.Value.Month;
                    Year = value.Value.Year;
                }
            }
        }

        private TimeSpan _selectedTime;
        public TimeSpan SelectedTime {
            get => _selectedTime;
            set {
                this.RaiseAndSetIfChanged(ref _selectedTime, value);
                Hour = value.Hours;
            }
        }


        private Client _client;
        private Esthetician _esthetician;
        private String _detail;
        private User _currentLoggedUser;
        
        private AppointmentManager _am;


        public BookedAppointment BookedAppointment => new BookedAppointment{
            Day = Day,
            Month = Month,
            Year = Year,
            Hour = Hour,
            Client = Client,
            ClientId = Client?.ID ?? 0,
            Esthetician = Esthetician,
            EstheticianId = Esthetician?.ID ?? 0,
            Detail = Detail
        };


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

        public AppointmentManager Am {
            get => _am;
            set => this.RaiseAndSetIfChanged(ref _am, value);
        }
        public ReactiveCommand<Unit, BookedAppointment> GetBookedAppointmentCommand { get; }

        public ReactiveCommand<Unit, Unit> AddAppointmentCommand { get; }
        public ReactiveCommand<Unit, Unit> RemoveAppointmentCommand { get; }

        public BookAppointmentViewModel(){}

        public BookAppointmentViewModel(BookedAppointment bookedAppointment,UserManager userManager){
            Day = bookedAppointment.Day;
            Month = bookedAppointment.Month; 
            Year = bookedAppointment.Year;
            Hour = bookedAppointment.Hour;
            Esthetician = bookedAppointment.Esthetician;
            Detail = bookedAppointment.Detail;
            if (userManager.currentLoggedUser is Client client){
                Client = client;
                CurrentLoggedUser = client;
            }else{
                throw new Exception("Only clients can book appointments.");
            }

            AvailableEstheticians = userManager.db.Esthetician.OfType<Esthetician>().ToList();

            Am = new AppointmentManager();

            GetBookedAppointmentCommand = ReactiveCommand.Create<BookedAppointment>(GetBookedAppointment);
            AddAppointmentCommand = ReactiveCommand.Create(AddAppointment);
            RemoveAppointmentCommand = ReactiveCommand.Create(RemoveAppointment);
        }

        public BookedAppointment GetBookedAppointment(){
            return new BookedAppointment(){
                Day = Day,
                Month = Month,
                Year = Year,
                Hour = Hour,
                Client = Client,
                ClientId = Client.ID,
                Esthetician = Esthetician,
                EstheticianId = Esthetician.ID,
                Detail = Detail
            };
        }


       
        public void AddAppointment(){
            if(Am.VerifyNoConflict(BookedAppointment) && !Am.HasExistingAppointment((Client)CurrentLoggedUser)){
                Am.ScheduleAppointment(BookedAppointment);
            }
        }

        //This should be in the profile (They should be able to see their appointment there and thats where they choose to delete it)
        public void RemoveAppointment(){
            if(CurrentLoggedUser == Client){
                Am.ClientCancelAppointment(Client);
            }else{
                Am.EmployeeCancelAppointment(Day, Month, Year, Hour, Esthetician);
            }
        }

        

    }

}