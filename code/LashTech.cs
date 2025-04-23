namespace code {
    public class LashTech : Esthetician {
        public int ID{get;set;}
        public string FirstName{get;set;}
        public string LastName{get;set;}
        public string Username{get;set;}
        public string Password{get;set;}

        private SalonContext _context;

        public LashTech(SalonContext context){
            _context = context;
        }
        private String[] AllTypes = {"Wispy Lashes", "Bold Lashes"};
        private int[] LashUses = {0, 0}; // wispy, bold
        private int GlueUses = 0;
        public String Type {get; set;}

        public LashTech(){}

        public LashTech(String firstname, String lastname, String username, String password, SalonContext context) : base(firstname, lastname, username, password, context) { }

        public override void DoService() {
            ResourceManager.UseResource("Sanitizing Wipes", 2);
            ResourceManager.UseResource("Eye Tape", 2);
            
            int index = Array.IndexOf(AllTypes, Type);
            if(LashUses[index] >= 200) {
                ResourceManager.UseResource(AllTypes[index], 1); // only goes down in the db after 200 uses
                LashUses[index] = 0;
            }
            if(Type == "Wispy Lashes") {
                LashUses[0] += 25;
                GlueUses += 25;
            } else if(Type == "Bold Lashes") {
                LashUses[1] += 50;
                GlueUses += 50;
            }
            if(GlueUses >= 100) {
                ResourceManager.UseResource("Lash Glue", 1); // only goes down in the db after 100 uses
                GlueUses = 0;
            }
            Restock();
        }

        public override void Restock() {
            if (ResourceManager.GetResource("Sanitizing Wipes").count <= 1)
                ResourceManager.AddResource("Sanitizing Wipes", 40);

            if (ResourceManager.GetResource("Eye Tape").count <= 1)
                ResourceManager.AddResource("Eye Tape", 40);

            if (ResourceManager.GetResource("Lash Glue").count <= 1)
                ResourceManager.AddResource("Lash Glue", 5);

            foreach(String type in AllTypes) {
                if(ResourceManager.GetResource(type).count <= 1)
                    ResourceManager.AddResource(type, 3);
            }
        }
    }
}
