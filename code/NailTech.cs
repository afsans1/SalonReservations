using System.Data.Common;

namespace code {
    public class NailTech : Esthetician {
        private String[] AllColours = {"Red Nail Polish", "Green Nail Polish", "Blue Nail Polish"};
        private int[] NailPolishUses = {0, 0, 0}; // red, green, blue
        public String Colour {get; set;}
        
        public NailTech(String firstname, String lastname, String username, String password) : base(firstname, lastname, username, password) {}
       
        public override void DoService() {
            ResourceManager.UseResource("Sanitizing Wipes", 2);
            ResourceManager.UseResource("Nail File", 1);
            
            int index = Array.IndexOf(AllColours, Colour);
            NailPolishUses[index] += 2;  // two coats per service!
            if(NailPolishUses[index] >= 16) {
                ResourceManager.UseResource(AllColours[index], 1);
                NailPolishUses[index] = 0;
            }

            Restock();
        }

        public override void Restock() {
            if(ResourceManager.GetResource("Sanitizing Wipes").count <= 1)
                ResourceManager.AddResource("Sanitizing Wipes", 20);
            
            if(ResourceManager.GetResource("Nail File").count <= 1)
                ResourceManager.AddResource("Nail File", 10);

            foreach(String colour in AllColours) {
                if(ResourceManager.GetResource(colour).count <= 1)
                    ResourceManager.AddResource(colour, 5);
            }
        }
    }
}