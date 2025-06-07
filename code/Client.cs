namespace code {
    public class Client : User {
        public BookedAppointment? BookedAppointment {get; set;}
        public int Balance {get; set;}

        public Client() {}
        
        public Client(String firstname, String lastname, String username, String password) : base(firstname, lastname, username, password){
            this.BookedAppointment = null;
            this.Balance = 100;
        }
        public Client(String firstname, String lastname, String username, String password, BookedAppointment? bookedappointment, int balance) : base(firstname, lastname, username, password)
        {
            this.BookedAppointment = bookedappointment;
            this.Balance = balance;
        }

        // Shows the clients appointment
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