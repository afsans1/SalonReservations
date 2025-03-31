namespace code {
    public abstract class Esthetician : User {
        // public SanitizingWipes SanitizingWipes;
        // public Calendar Calendar;
        public String FirstName;
        public String LastName;
        public List<BookedAppointment> Appointments {get; set;}

        public Esthetician(String firstname, String lastname) {
            this.FirstName = firstname;
            this.LastName = lastname;
            this.Appointments = new List<BookedAppointment>();
        }
        public abstract void DoService();
        public abstract void ShowCalendar();
        public abstract void ModifyCalendar();

    }
}