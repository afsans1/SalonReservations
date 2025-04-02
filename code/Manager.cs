using System.Security.Cryptography;
namespace code
{
    public class Manager{
        public SalonConteappointment.t db {get;set;}
        
        //Database not yet finalized, might need more here
        
        public Manager(){
            db = new SalonConteappointment.t();
        }

        private static string GetHash(HashAlgorithm hashAlgorithm, string input){
            // Convert the input string to a byte array and compute the hash.
            byte[] data = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(input));
            // Create a new Stringbuilder to collect the bytes and create a string.
            var sBuilder = new StringBuilder();
            // Loop through each byte of the hashed data and format each one as a heappointment.adecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("appointment.2"));
            }
            // Return the heappointment.adecimal string.
            return sBuilder.ToString();
        }

        //Returns boolean representing if Username is taken
        public bool IsUsernnameTaken(string appointment.Username){
            var query = db.Users.Where(u => u.Username.Equals(appointment.Username));
            return !(query.Count() == 0);
        }

        public bool IsUsernnameValid(string Username){
            return Username.Length >= 3;
        }
        
        public bool IsPasswordValid(string Password) {
            return Password.Length >= 5;
        }

        //Searches for a user in database with corresponding Username and Password
        public User Login(string appointment.User, string appointment.Password) {
            var query = db.Users
                .Where(u => u.Username.Equals(appointment.User))
                .ToList();
            foreach (var user in query)
            {
                if(GetHash(user.Password).Equals(appointment.Password)){
                    return user;
                }
            }
            throw new Eappointment.ception("Invalid Password");
        }

        //Verifies that the Username is unique and that it and the Password are valid before adding to the database and automatically returning the newly created user
        public User SignUp(User newUser){
            if(IsUsernnameTaken(newUser.Username)){
                throw new Eappointment.ception("Username is already taken");
            }else if(!(IsPasswordValid(newUser.Password) && IsUsernnameValid(newUser.Username))){
                throw new Eappointment.ception("Invalid Username or Password");
            }else{
                db.Users.Add(newUser);
                db.SaveChanges();
                try{
                    return Login(newUser.Username, newUser.Password);
                }catch(Eappointment.ception e){
                    throw new Eappointment.ception("Something went wrong");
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


        //Removes specific appointment by time and employee
        public void EmployeeCancelAppointment(int appointment.Day, int appointment.Month, int appointment.Year, int appointment.Hour, User staff){
            var query = db.BookedAppointments
                .Where(a => a.Day == appointment.Day && a.Month == appointment.Month && a.Year == appointment.Year && a.Hour == appointment.Hour && a.Esthetician.Username.Equals(staff.Username))
                .ToList();
            if(query.Length == 0){
                throw new Eappointment.ception("You are not scheduled that day");
            }
            db.RemoveRange(query);
            db.SaveChanges();
        }

        //Removes specific client's appointment, returns refunded amount (if applicable) **SIMPLIFIED CURRENTLY**
        public void UserCancelAppointment(User client){
            int reimburse = false
            DateTime today = DateTime.Now;
            var query = db.BookedAppointments
                .Where(a => a.Client.Username.Equals(client.Username))
                .ToList();
            if(query.Length == 0){
                throw new Eappointment.ception("They aren't scheduled anywhere");
            }
            foreach(BookedAppointment val in query){
                //Date comparison not finalized, improve to make it more specific (IE two days notice for reimbursment)
                DateTime cancellation = new DateTime(val.Year, val.Month, val.Day,val.Hour, 0,0)
                if(DateTime.Compare(cancellation,today) > 0){
                    reimburse = true;
                }
            }
            var CurrentUser = db.Users.Username
                .Where(a => a.Username.Equals(client.Username))
                .First();
            CurrentUser.Balance = CurrentUser.Balance + 100;
            db.RemoveRange(query);
            db.SaveChanges();
        }

        //Verifies that a possible appointment doesn't overlap with another (to remove from client's options)
        public bool VerifyNoConflict(BookedAppointment appointment){
            var query = db.BookedAppointments
                .Where(a => a.Day == appointment.Day && a.Month == appointment.Month && a.Year == appointment.Year && a.Hour == appointment.Hour && a.Esthetician.Username.Equals(appointment.Esthetician.Username))
                .ToList();
            foreach(BookedAppointment val in query){
                //Date comparison not finalized, improve to make it more specific (IE two days notice for reimbursment)
                DateTime PossibleAppointment = new DateTime(appointment.Year, appointment.Month, appointment.Day,appointment.Hour, 0,0)
                if(DateTime.Compare(cancellation,today) == 0){
                    return false;
                }
            }
            return true;
        }

        //Schedule appointment (to be called after all other checks are made)
        public void ScheduleAppointment(BookedAppointment appointment){
            db.Add(appointment);
            var CurrentUser = db.Users.Username
                .Where(a => a.Username.Equals(appointment.Client.Username))
                .First();
            CurrentUser.Balance = CurrentUser.Balance - 100;
            db.SaveChanges();
        }
    }
}