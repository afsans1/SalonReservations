using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace code
{
    public class UserManager
    {
        public User currentLoggedUser { get; set; }

        public SalonContext db { get; set; }

        public UserManager(SalonContext context)
        {
            db = context;
        }

        // public UserManager(){
        //     db = new SalonContext();
        // }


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


        //Returns boolean representing if Username is taken
        public bool IsUsernnameTaken(string xUsername)
        {
            var query1 = db.Client.Where(u => u.Username.Equals(xUsername));
            var query2 = db.Esthetician.Where(u => u.Username.Equals(xUsername));
            return !(query1.Count() == 0 && query2.Count() == 0);
        }

        public bool IsUsernnameValid(string Username)
        {
            return Username.Length >= 3;
        }

        public bool IsPasswordValid(string Password)
        {
            return Password.Length >= 5;
        }

        //Searches for a user in database with corresponding Username and Password
        public User Login(string xUsername, string xPassword)
        {
            var query1 = db.Client
                .Where(u => u.Username.Equals(xUsername))
                .ToList();
            var query2 = db.Esthetician
                .Where(u => u.Username.Equals(xUsername))
                .ToList();
            //Could be simplified with some other query... probably
            //Hashing has failed for now
            foreach (var client in query1)
            {
                if (client.Password == xPassword)
                {
                    return client;
                }
            }
            foreach (var staff in query2)
            {
                if (staff.Password == xPassword)
                {
                    return staff;
                }
            }
            throw new Exception("Invalid Password");
        }

        //Verifies that the Username is unique and that it and the Password are valid before adding to the database and automatically returning the newly created Client
        public User SignUp(Client newClient)
        {
            if (IsUsernnameTaken(newClient.Username))
            {
                throw new Exception("Username is already taken");
            }
            else if (!IsUsernnameValid(newClient.Username))
            {
                throw new Exception("Invalid Username or Password");
            }
            else
            {
                db.Client.Add(newClient);
                db.SaveChanges();
                try
                {
                    return Login(newClient.Username, newClient.Password);
                }
                catch (Exception)
                {
                    throw new Exception("Something went wrong");
                }
            }
        }

        //Changes the Password of given user to newPassword (this assumes that the method will only be called by the currently logged user)
        public void ChangePassword(User user, string newPassword)
        {
            var query1 = db.Client
                .Where(u => u.Username.Equals(user.Username))
                .ToList();
            var query2 = db.Esthetician
                .Where(u => u.Username.Equals(user.Username))
                .ToList();
            user.Password = GetHash(newPassword);
            //KEEP EYE ON THIS, DON'T FULLY TRUST    
            // query1.ForEach(u => u.Password = GetHash(newPassword));
            // query2.ForEach(u => u.Password = GetHash(newPassword));
            query1.ForEach(u => u.Password = GetHash(newPassword));
            query2.ForEach(u => u.Password = GetHash(newPassword));
            db.SaveChanges();
        }

        //Removes all record of user, whether they be staff or client
        public void DeleteUser(User user)
        {
            var query1 = db.Client
                .Where(u => u.Username.Equals(user.Username))
                .ToList();
            var query2 = db.Esthetician
                .Where(u => u.Username.Equals(user.Username))
                .ToList();
            var query3 = db.BookedAppointment
                .Where(a => a.Client.Username.Equals(user.Username))
                .ToList();
            var query4 = db.BookedAppointment
                .Where(a => a.Esthetician.Username.Equals(user.Username))
                .ToList();
            db.RemoveRange(query3);
            db.RemoveRange(query4);
            db.RemoveRange(query1);
            db.RemoveRange(query2);
            db.SaveChanges();
        }

        public void DeleteUserAppointment(User user)
        {
            var query1 = db.Client
                .Where(u => u.Username.Equals(user.Username))
                .ExecuteUpdate(u => u.SetProperty(x => x.BookedAppointment, x => null));
            db.SaveChanges();
        }
   }
}