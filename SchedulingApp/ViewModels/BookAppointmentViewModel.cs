using code;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace SchedulingApp.ViewModels {
    public partial class BookAppointmentViewModel : ObservableObject {
        [ObservableProperty]
        private int day;
        [ObservableProperty]
        private int month;
        [ObservableProperty]
        private int year;
        [ObservableProperty]
        private int hour;
        [ObservableProperty]
        private Client client;
        [ObservableProperty]
        private Esthetician esthetician;
        [ObservableProperty]
        private String detail;
        [ObservableProperty]
        private User currentLoggedUser;
        [ObservableProperty]
        private SalonContext db;

        [ObservableProperty]
        private AppointmentManager am;

        public List<Esthetician> AvailableEstheticians { get; }


        public BookAppointmentViewModel(){}

        public BookAppointmentViewModel(BookedAppointment bookedAppointment,UserManager userManager){
            Day = bookedAppointment.Day;
            Month = bookedAppointment.Month; 
            Year = bookedAppointment.Year;
            Hour = bookedAppointment.Hour;
            Esthetician = bookedAppointment.Esthetician;
            Detail = bookedAppointment.Detail;
            currentLoggedUser = userManager.currentLoggedUser;
            AvailableEstheticians = userManager.db.Esthetician.ToList();
        }

        public BookedAppointment GetBookedAppointment(){
            return new BookedAppointment(){
                Day = this.Day,
                Month = this.Month, 
                Year = this.Year,
                Hour = this.Hour,
                Client = this.Client,
                Esthetician = this.Esthetician,
                Detail = this.Detail
            };
        }

        [RelayCommand]
        public void addAppointment(BookedAppointment bookedAppointment){
            if(Am.VerifyNoConflict(bookedAppointment)){
                Am.ScheduleAppointment(bookedAppointment);
            }
        }

        [RelayCommand]
        public void removeAppointment(BookedAppointment bookedAppointment){
            if(currentLoggedUser == client){
                Am.ClientCancelAppointment(client);
            }else{
                Am.EmployeeCancelAppointment(day, month, year, hour, esthetician);
            }
        }

    }

}