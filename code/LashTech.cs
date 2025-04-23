namespace code {
    public class LashTech : Esthetician {
        // public Calendar Calendar;
        public int ID{get;set;}

        public string FirstName{get;set;}
        public string LastName{get;set;}
        public string Username{get;set;}
        public string Password{get;set;}
        public LashTech(){}
        public LashTech(String firstname, String lastname, String username, String password) : base(firstname, lastname, username, password) { }
        
        // public override void DoService() {
        //     throw new NotImplementedException();
        // }

        // public override void AddResources() {
        //     throw new NotImplementedException();
        // }
    }
}
