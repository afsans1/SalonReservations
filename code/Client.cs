namespace code {
    public class Client : User {
        // public Calendar Calendar;
        public BookedAppointment BookedAppointment {get; set;}
        public String FirstName {get; set;}
        public String LastName {get; set;}
        public int Balance {get; set;}

        public Client(String FirstName, String LastName, BookedAppointment BookedAppointment) {
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.BookedAppointment = BookedAppointment;
            // get data for Balance from the database
        }
        
        public void showCalendar() {
            if(BookedAppointment != null) {
                Console.WriteLine(this.FirstName + " " + this.LastName + "'s " + BookedAppointment.Detail + ": \n" + " on" +
                BookedAppointment.Day + "/" + BookedAppointment.Month + "/" + BookedAppointment.Year + " at " + BookedAppointment.Hour + 
                " with " + BookedAppointment.Esthetician.FirstName + " " + BookedAppointment.Esthetician.LastName);
            } else {
                Console.WriteLine("You have no appointment scheduled!");
            }
        }
    }
}