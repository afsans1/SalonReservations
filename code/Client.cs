namespace code {
    public class Client : User {
        // public Calendar Calendar;
        public BookedAppointment? BookedAppointment {get; set;}
        public String FirstName {get; set;}
        public String LastName {get; set;}
        public int Balance {get; set;}
        public String Username {get; set;}

        public Client(String FirstName, String LastName, BookedAppointment? BookedAppointment, String Username) {
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.BookedAppointment = BookedAppointment;
            this.Username = Username;
            // get data for Balance from the database
        }

        public String showCalendar() {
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