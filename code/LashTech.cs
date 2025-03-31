namespace code {
    public class LashTech : Esthetician {
        // public Calendar Calendar;
        public List<BookedAppointment> Appointments {get; set;}
        public LashTech(String firstname, String lastname) : base(firstname, lastname) {
            this.Appointments = new List<BookedAppointment>();
        }
        public override void DoService() {
            // lower inventory in the database, tbd later
        }
        public override void ShowCalendar() {
            foreach (BookedAppointment Appointment in Appointments) {
                Console.WriteLine(Appointment.Client.FirstName + " " + Appointment.Client.LastName + "'s Lash Appointment on " + Appointment.Day + " " + 
                    Appointment.Month + " " + Appointment.Year + ", with " + Appointment.Esthetician.FirstName + " " + Appointment.Esthetician.LastName + ": " + Appointment.Detail);
            }
        }
        public override void ModifyCalendar(int day, int month, int year, Client client, String detail) {
            BookedAppointment newAppointment = new BookedAppointment(day, month, year, client, this, detail);
            Appointments.Add(newAppointment);
        }

    }
}
