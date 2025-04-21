namespace code {
    public class ResourceManager {

        public SalonContext db {get;set;}

        public ResourceManager(){
            db = new SalonContext();
        }

        public void UseResource(String item) {

            // nail polish down after 15 uses
            // wipes, nail files go down every time
            // lashes wispy: 25   bold: 50
            // lash glue
        }



    }
}