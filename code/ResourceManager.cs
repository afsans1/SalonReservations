namespace code {
    public class ResourceManager {

        private SalonContext Db {get; set;}

        public ResourceManager() {
            Db = new SalonContext();
        }

        public void UseResource(String item, int quantity) {
            var resource = GetResource(item);
            resource.count -= quantity;
            if (resource.count < 0) 
                resource.count = 0;
            Db.SaveChanges();
        }

        public void AddResource(String item, int quantity) {
            var resource = GetResource(item);
            resource.count += quantity;
            Db.SaveChanges();
        }

        public Resources GetResource(String item) {
            var resource = Db.Resources
                .Where(r => r.type.Equals(item))
                .FirstOrDefault();

            return resource;
        }


        //      nail polish down after 15 uses
        //     // wipes, nail files go down every time
        //     // lashes wispy: 25   bold: 50
        //     // lash glue after 100 clients
        //     // acrylic powder 
               // eye tape goes down by 2 every visit
            

    }
}