using System.Data.Common;
using System.Dynamic;

namespace code {
    public class NailTech : Esthetician {
        public int ID{get;set;}
        public string FirstName{get;set;}
        public string LastName{get;set;}
        public string Username{get;set;}
        public string Password{get;set;}

        private SalonContext _context;

        public NailTech(SalonContext context){
            _context = context;
        }
        private String[] AllColours = {"Red Nail Polish", "Green Nail Polish", "Blue Nail Polish"};
        private int[] NailPolishUses = {0, 0, 0}; // red, green, blue
        private int AcrylicUses = 0;
        public String Colour {get; set;}
        public String Type {get; set;}

        public NailTech() {}
        
        public NailTech(String firstname, String lastname, String username, String password, SalonContext context) : base(firstname, lastname, username, password, context) {}
       
        public override void DoService() {
            ResourceManager.UseResource("Sanitizing Wipes", 2);
            ResourceManager.UseResource("Nail File", 1);
            
            int index = Array.IndexOf(AllColours, Colour);
            NailPolishUses[index] += 2;  // two coats per service!
            if(NailPolishUses[index] >= 16) {
                ResourceManager.UseResource(AllColours[index], 1); // only goes down in the db after 16 uses
                NailPolishUses[index] = 0;
            }
            if(Type == "Acrylic") {
                AcrylicUses++;
                if(AcrylicUses >= 100) {
                    ResourceManager.UseResource("Acrylic Powder", 1); // only goes down in the db after 100 uses
                    AcrylicUses = 0;
                }
            }
            Restock();
        }

        public override void Restock() {
            if(ResourceManager.GetResource("Sanitizing Wipes").count <= 1)
                ResourceManager.AddResource("Sanitizing Wipes", 40);
            
            if(ResourceManager.GetResource("Nail File").count <= 1)
                ResourceManager.AddResource("Nail File", 20);

            if(ResourceManager.GetResource("Acrylic Powder").count <= 1)
                ResourceManager.AddResource("Acrylic Powder", 1);

            foreach(String colour in AllColours) {
                if(ResourceManager.GetResource(colour).count <= 1)
                    ResourceManager.AddResource(colour, 5);
            }
        }
    }
}