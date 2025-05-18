namespace code {
    public abstract class Esthetician : User {
        public string Display => $"{FirstName} {LastName} ({Username})";

        public int ID{get;set;}
        public List<BookedAppointment>? Appointments {get; set;}

        private SalonContext _context;

        public Esthetician(SalonContext context){
            _context = context;
        }

        public Esthetician() {}

        public Esthetician(String firstname, String lastname, String username, String password, SalonContext context) : base(firstname, lastname, username, password) {
            this.Appointments = new List<BookedAppointment>();
        }

        public abstract void DoService(ResourceManager resourceManager);

        public abstract void Restock(ResourceManager resourceManager);

        // Shows an estheticians appointments
        public override String ShowCalendar() {
            String Calendar = "";
            foreach(BookedAppointment Appointment in Appointments) {
                Calendar += Appointment.Client.FirstName + " " + Appointment.Client.LastName + "'s Appointment on " + Appointment.Day + "/" + 
                    Appointment.Month + "/" + Appointment.Year + " at " + Appointment.Hour + ", with " + Appointment.Esthetician.FirstName + " " + Appointment.Esthetician.LastName + ": " + Appointment.Detail + "\n";
            }
            return Calendar;
        }

        // Adds a new appointment to the estheticians calendar
        public void ModifyCalendar(int day, int month, int year, int Hour, Client client, String detail) {
            BookedAppointment newAppointment = new BookedAppointment(day, month, year, Hour, client, this, detail);
            Appointments.Add(newAppointment);
        }
    }
}