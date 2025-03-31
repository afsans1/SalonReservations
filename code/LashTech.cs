namespace code {
    public class LashTech : Esthetician {
        // public Calendar Calendar;
        public LashTech(String firstname, String lastname) : base(firstname, lastname) { }
        public override void DoService() {
            // lower inventory in the database
        }
        public override void ShowCalendar() {
            for (int i = 0; i < Appointments.Count; i++) {
                Console.WriteLine("Appointment on" + Appointments[i].Day )
            }
        }
        public override void ModifyCalendar() {

        }

    }
}