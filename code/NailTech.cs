using System.Data.Common;

namespace code {
    public class NailTech : Esthetician {
        public string NailPolishColour { get; set; }
        public string Type { get; set; }
        private int RedNailPolishUses;
        private int GreenNailPolishUses;
        private int BlueNailPolishUses;
        public NailTech(String firstname, String lastname, String username, String password) : base(firstname, lastname, username, password) {
            RedNailPolishUses = 0;
            GreenNailPolishUses = 0;
            BlueNailPolishUses = 0;
        }
       
        public override void DoService() {
            ResourceManager.UseResource("Sanitizing Wipes", 1);
            ResourceManager.UseResource("Nail File", 1);
            
            if (NailPolishColour == "RedNailPolish") {
                RedNailPolishUses += 2;  
                if (RedNailPolishUses >= 16) {
                    ResourceManager.UseResource("RedNailPolish", 1);
                    RedNailPolishUses = 0;
                }
            }
            else if (NailPolishColour == "GreenNailPolish") {
                GreenNailPolishUses += 2;
                if (GreenNailPolishUses >= 16) {
                    ResourceManager.UseResource("GreenNailPolish", 1);
                    GreenNailPolishUses = 0;
                }
            }
            else if (NailPolishColour == "BlueNailPolish") {
                BlueNailPolishUses += 2;
                if (BlueNailPolishUses >= 16) {
                    ResourceManager.UseResource("BlueNailPolish", 1);
                    BlueNailPolishUses = 0;
                }
            }
        }

        public override void Restock() {
            ResourceManager.AddResource("Sanitizing Wipes", 30);
            ResourceManager.AddResource("Nail File", 30);
            ResourceManager.AddResource("RedNailPolish", 5);
            ResourceManager.AddResource("GreenNailPolish", 5);
            ResourceManager.AddResource("BlueNailPolish", 5);
        }
    }
}