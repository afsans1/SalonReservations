namespace code {
    public abstract class Esthetician : User {
        // public SanitizingWipes SanitizingWipes;
        // public Calendar Calendar;
        public String FirstName {get; set;}
        public String LastName {get; set;}
        public List<BookedAppointment>? Appointments {get; set;}
        public String Username {get; set;}

        public Esthetician(String firstname, String lastname, String username) {
            this.FirstName = firstname;
            this.LastName = lastname;
            this.Appointments = new List<BookedAppointment>();
            this.Username = username;
        }
        public abstract void DoService();
        public String ShowCalendar() {
            String Calendar = "";
            foreach (BookedAppointment Appointment in Appointments) {
                Calendar += Appointment.Client.FirstName + " " + Appointment.Client.LastName + "'s Appointment on " + Appointment.Day + "/" + 
                    Appointment.Month + "/" + Appointment.Year + " at " + Appointment.Hour + ", with " + Appointment.Esthetician.FirstName + " " + Appointment.Esthetician.LastName + ": " + Appointment.Detail + "\n";
            }
            return Calendar;
        }
        public void ModifyCalendar(int day, int month, int year, int Hour, Client client, String detail) {
            BookedAppointment newAppointment = new BookedAppointment(day, month, year, Hour, client, this, detail);
            Appointments.Add(newAppointment);
        }
    }
}