namespace code {
    public class Client : User {
        // public Calendar Calendar;
        public BookedAppointment? BookedAppointment {get; set;}
        public int Balance {get; set;}

        public Client(String firstname, String lastname, String username, String password, BookedAppointment? bookedappointment) : base(firstname, lastname, username, password){
            this.BookedAppointment = bookedappointment;
            // get data for Balance from the database
        }

        public override String ShowCalendar() {
            if(BookedAppointment != null) {
                return this.FirstName + " " + this.LastName + "'s " + BookedAppointment.Detail + ": \n" + " on " +
                BookedAppointment.Day + "/" + BookedAppointment.Month + "/" + BookedAppointment.Year + " at " + BookedAppointment.Hour + 
                " with " + BookedAppointment.Esthetician.FirstName + " " + BookedAppointment.Esthetician.LastName;
            } else {
                return "You have no appointment scheduled!";
            }
        }
    }
}