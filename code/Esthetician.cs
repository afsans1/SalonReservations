namespace code {
    public abstract class Esthetician : User {
        // public SanitizingWipes SanitizingWipes;
        // public Calendar Calendar;
        public String FirstName;
        public String LastName;

        public Esthetician(String firstname, String lastname) {
            this.FirstName = firstname;
            this.LastName = lastname;
        }
        public abstract void DoService();
        public abstract void ShowCalendar();
        public abstract void ModifyCalendar(int day, int month, int year, Client client, String detail);

    }
}