namespace code {
    public abstract class User {
        //Fetch api for calendar
        // public Calendar Calendar;
        public String FirstName {get; set;}
        public String LastName {get; set;}
        public String Username {get; set;}
        public UserManager Manager {get;}

        public User(String firstname, String lastname, String username) {
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Username = username;
            this.Manager = new Manager();
        }

        public abstract String ShowCalendar();
    }
}