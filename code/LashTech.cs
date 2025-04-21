namespace code {
    public class LashTech : Esthetician {
        // public Calendar Calendar;
        public LashTech(String firstname, String lastname, String username, String password) : base(firstname, lastname, username, password) { }
        
        public override void DoService() {
            ResourceManager.UseResource("Sanitizing Wipes", 1);
            ResourceManager.UseResource("Lash Glue", 1);
        }

        public override void Restock() {
            throw new NotImplementedException();
        }
    }
}
