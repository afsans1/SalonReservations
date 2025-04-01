namespace code {
    public abstract class Esthetician : User {
        // public SanitizingWipes SanitizingWipes;
        // public Calendar Calendar;
        public String FirstName {get; set;}
        public String LastName {get; set;}
        public List<BookedAppointment> Appointments {get; set;}

        public Esthetician(String firstname, String lastname) {
            this.FirstName = firstname;
            this.LastName = lastname;
            this.Appointments = new List<BookedAppointment>();
        }
        public abstract void DoService();
        public void ShowCalendar() {
            foreach (BookedAppointment Appointment in Appointments) {
                Console.WriteLine(Appointment.Client.FirstName + " " + Appointment.Client.LastName + "'s Appointment on " + Appointment.Day + "/" + 
                    Appointment.Month + "/" + Appointment.Year + "at " + Appointment.Hour + ", with " + Appointment.Esthetician.FirstName + " " + Appointment.Esthetician.LastName + ": " + Appointment.Detail);
            }
        }
        public void ModifyCalendar(int day, int month, int year, int Hour, Client client, String detail) {
            BookedAppointment newAppointment = new BookedAppointment(day, month, year, Hour, client, this, detail);
            Appointments.Add(newAppointment);
        }
    }
}