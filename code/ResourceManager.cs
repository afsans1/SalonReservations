using code;

namespace code {
    public class ResourceManager {
        private SalonContext _context;

        public ResourceManager(SalonContext context) {
            _context = context;
        }

        // Makes specified resource(item) amount go down by the given quantity in the database
        public void UseResource(String item, int quantity) {
            var resource = GetResource(item);
            resource.count -= quantity;
            if (resource.count < 0) 
                resource.count = 0;
            _context.SaveChanges();
        }

        // Makes specified resource(item) amount go up by the given quantity in the database
        public void AddResource(String item, int quantity) {
            var resource = GetResource(item);
            resource.count += quantity;
            _context.SaveChanges();
        }

        // Gets specified resource from the database
        public Resources GetResource(String item) {
            var resource = _context.Resources
                .Where(r => r.type.Equals(item))
                .FirstOrDefault();

            return resource;
        }

    }
}