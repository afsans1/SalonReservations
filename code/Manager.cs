using System.Security.Cryptography;
namespace code
{
    public class Manager{
        public SalonContext db {get;set;}
        
        //Database not yet finalized, might need more here
        
        public Manager(){
            db = new SalonContext();
        }

        private static string GetHash(HashAlgorithm hashAlgorithm, string input){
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
        public bool IsUsernnameTaken(string xUsername){
            var query = db.Users.Where(u => u.Username.Equals(xUsername));
            return !(query.Count() == 0);
        }

        public bool IsUsernnameValid(string Username){
            return Username.Length >= 3;
        }
        
        public bool IsPasswordValid(string Password) {
            return Password.Length >= 5;
        }

        //Searches for a user in database with corresponding Username and Password
        public User Login(string xUser, string xPassword) {
            var query = db.Users
                .Where(u => u.Username.Equals(xUser))
                .ToList();
            foreach (var user in query)
            {
                if(GetHash(user.Password).Equals(xPassword)){
                    return user;
                }
            }
            throw new Exception("Invalid Password");
        }

        //Verifies that the Username is unique and that it and the Password are valid before adding to the database and automatically returning the newly created user
        public User SignUp(User newUser){
            if(IsUsernnameTaken(newUser.Username)){
                throw new Exception("Username is already taken");
            }else if(!(IsPasswordValid(newUser.Password) && IsUsernnameValid(newUser.Username))){
                throw new Exception("Invalid Username or Password");
            }else{
                db.Users.Add(newUser);
                db.SaveChanges();
                try{
                    return Login(newUser.Username, newUser.Password);
                }catch(Exception e){
                    throw new Exception("Something went wrong");
                }
            }
        }

        //Changes the Password of given user to newPassword (this assumes that the method will only be called by the currently logged user)
        public void ChangePassword(User user, string newPassword){
            var query = db.Users
                .SelectMany(mu => mu.Where(u => u.Username.Equals(user.Username)))
                .ToList();

            //KEEP EYE ON THIS, DON'T FULLY TRUST    
            query.ForEach(u => u.Password = GetHash(newPassword));
            db.SaveChanges();
        }

        //Removes all record of user, whether they be staff or client
        public void DeleteUser(User user){
            var query1 = db.Users
                .Where(u => u.Username.Equals(user.Username))
                .ToList();
            var query2 = db.BookedAppointments
                .Where(a => a.Client.Username.Equals(user.Username))
                .ToList();
            var query3 = db.BookedAppointments
                .Where(a => a.Esthetician.Username.Equals(user.Username))
                .ToList();
            db.RemoveRange(query2);
            db.RemoveRange(query3);
            db.RemoveRange(query1);
            db.SaveChanges();
        }


        // //Removes client's scheduled appointment (Will need to figure out how to return money if canceled early enough)
        // public void CancelAppointmentClient(User user){
        //     var query1 = db.Users.Where(u => u.Username.Equals(user.Username));
        //     var query2 = db.BookedAppointments.Where(a => a.Client.Username.Equals(user.Username));
        //     db.Remove(query2);
        //     query1.BookedAppointment = null;
        //     db.SaveChanges();
        // }


        //Removes specific appointment by date 
        public void CancelAppointment(int xDay, int xMonth, int xYear, User client){
            var query = db.BookedAppointments
                .Where(a => a.Day == xDay && a => a.Month == xMonth && a => a.Year == xYear && a.Client.Username.Equals(client.Username))
                .ToList();
            if(query.Length == 0){
                throw new Exception("You are not scheduled that day");
            }
            db.RemoveRange(query);
            db.SaveChanges();
        }

        //Removes all appoinments for a specific employee
        public void CancelAppointment(User esthetician){
            var query = db.BookedAppointments
                .Where(a => a.Esthetician.Username.Equals(esthetician.Username))
                .ToList();
            if(query.Length == 0){
                throw new Exception("They aren't scheduled anywhere");
            }
            db.RemoveRange(query);
            db.SaveChanges();
        }
    }
}