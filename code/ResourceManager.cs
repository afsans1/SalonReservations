using code;

namespace code {
    public class ResourceManager {
        private SalonContext _context;

        public ResourceManager(SalonContext context) {
            _context = context;
        }

        public void UseResource(String item, int quantity) {
            var resource = GetResource(item);
            resource.count -= quantity;
            if (resource.count < 0) 
                resource.count = 0;
            _context.SaveChanges();
        }

        public void AddResource(String item, int quantity) {
            var resource = GetResource(item);
            resource.count += quantity;
            _context.SaveChanges();
        }

        public Resources GetResource(String item) {
            var resource = _context.Resources
                .Where(r => r.type.Equals(item))
                .FirstOrDefault();

            return resource;
        }

    }
}