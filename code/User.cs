using System.Security.Cryptography;
using System.Text;
namespace code
{
    public abstract class User
    {
        private static string GetHash(string input)
        {
            SHA256 hashAlgorithm = SHA256.Create();
            // Convert the input string to a byte array and compute the hash.
            byte[] data = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(input));
            // Create a new Stringbuilder to collect the bytes and create a string.
            var sBuilder = new StringBuilder();
            // Loop through each byte of the hashed data and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            // Return the hexadecimal string.
            return sBuilder.ToString();
        }
        //Fetch api for calendar
        // public Calendar Calendar;
        public int ID { get; set; }
        public String FirstName { get; set; }
        public String LastName { get; set; }
        public String Username { get; set; }

        public String Password { get; set; }
        public UserManager Manager { get; }

        private SalonContext _context;

        public User(SalonContext context)
        {
            _context = context;
        }

        public User() { }
        public User(String firstname, String lastname, String username, String password)
        {
            this.FirstName = firstname;
            this.LastName = lastname;
            this.Username = username;
            this.Password = GetHash(password);
            this.Manager = new UserManager(_context);
        }

        public abstract String ShowCalendar();
    }
}