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

        // Makes resources in the database go down based on the type of service
        public override void DoService(ResourceManager resourceManager) {
            resourceManager.UseResource("Sanitizing Wipes", 2);
            resourceManager.UseResource("Eye Tape", 2);
            
            int index = Array.IndexOf(AllTypes, Type);
            if(LashUses[index] >= 200) {
                resourceManager.UseResource(AllTypes[index], 1); // only goes down in the db after 200 uses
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
                resourceManager.UseResource("Lash Glue", 1); // only goes down in the db after 100 uses
                GlueUses = 0;
            }
            Restock(resourceManager);
        }

        // Adds resources to the database when the amount is low
        public override void Restock(ResourceManager resourceManager) {
            if (resourceManager.GetResource("Sanitizing Wipes").count <= 1)
                resourceManager.AddResource("Sanitizing Wipes", 40);

            if (resourceManager.GetResource("Eye Tape").count <= 1)
                resourceManager.AddResource("Eye Tape", 40);

            if (resourceManager.GetResource("Lash Glue").count <= 1)
                resourceManager.AddResource("Lash Glue", 5);

            foreach(String type in AllTypes) {
                if(resourceManager.GetResource(type).count <= 1)
                    resourceManager.AddResource(type, 3);
            }
        }
    }
}
