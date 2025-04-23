using System.Data.Common;

namespace code {
    public class NailTech : Esthetician {
        // public Calendar Calendar;
        public int ID{get;set;}

        public string FirstName{get;set;}
        public string LastName{get;set;}
        public string Username{get;set;}
        public string Password{get;set;}

        private SalonContext _context;

        public NailTech(SalonContext context){
            _context = context;
        }
        public NailTech(){}
        public NailTech(String firstname, String lastname, String username, String password) : base(firstname, lastname, username, password) { }
       
        // public override void DoService() {
        //     // db.Resources
        // }

        // public override void AddResources() {
        //     throw new NotImplementedException();
        // }
    }
}