namespace code {
    public class NailTech : Esthetician {
        // public Calendar Calendar;
        public List<BookedAppointment> Appointments {get; set;}
        public NailTech(String firstname, String lastname) : base(firstname, lastname){
            this.Appointments = new List<BookedAppointment>();
        }
        public override void DoService() {
            // lower inventory in the database
        }
        public override void ShowCalendar() {

        }
        public override void ModifyCalendar() {

        }
    }
}