namespace code {
    public abstract class User {
        //Fetch api for calendar
        // public Calendar Calendar;
        public int ID {get;set;}
        public String FirstName {get; set;}
        public String LastName {get; set;}
        public String Username {get; set;}

        public String Password {get; set;}
        public UserManager Manager {get;}

        private SalonContext _context;

        public User(SalonContext context){
            _context = context;
        }

        public User() {}
        public User(String firstname, String lastname, String username, String password) {
            this.FirstName = firstname;
            this.LastName = lastname;
            this.Username = username;
            this.Password = password;
            this.Manager = new UserManager(_context);
        }

        public abstract String ShowCalendar();
    }
}