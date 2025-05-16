using System.Security.Cryptography;
namespace code
{
    public class AppointmentManager{
         
        public SalonContext db {get;set;}

        public AppointmentManager(){
            db = new SalonContext();
        }

        //Removes specific appointment by time and employee
        public void EmployeeCancelAppointment(int xDay, int xMonth, int xYear, int xHour, Esthetician staff){
            var query = db.BookedAppointment
                .Where(a => a.Day == xDay && a.Month == xMonth && a.Year == xYear && a.Hour == xHour && a.Esthetician.Username.Equals(staff.Username))
                .ToList();
            if(query.Count == 0){
                throw new Exception("You are not scheduled that day");
            }
            db.RemoveRange(query);
            db.SaveChanges();
        }

        //Removes specific client's appointment, returns refunded amount (if applicable) **SIMPLIFIED CURRENTLY**
        public void ClientCancelAppointment(Client client){
            bool reimburse = false;
            DateTime today = DateTime.Now;
            var query = db.BookedAppointment
                .Where(a => a.Client.Username.Equals(client.Username))
                .ToList();
            if(query.Count == 0){
                throw new Exception("They aren't scheduled anywhere");
            }
            foreach(BookedAppointment val in query){
                //Date comparison not finalized, improve to make it more specific (IE two days notice for reimbursment)
                DateTime cancellation = new DateTime(val.Year, val.Month, val.Day,val.Hour, 0,0);
                if(DateTime.Compare(cancellation,today) > 0){
                    reimburse = true;
                }
            }
            var CurrentUser = db.Client
                .Where(a => a.Username.Equals(client.Username))
                .First();
            CurrentUser.Balance = CurrentUser.Balance + 100;
            db.RemoveRange(query);
            db.SaveChanges();
        }

        //Verifies that a possible appointment doesn't overlap with another (to remove from client's options)
        public bool VerifyNoConflict(BookedAppointment appointment){
            var query = db.BookedAppointment
                .Where(a => a.Day == appointment.Day && a.Month == appointment.Month && a.Year == appointment.Year && a.Hour == appointment.Hour && a.Esthetician.Username.Equals(appointment.Esthetician.Username))
                .ToList();
            DateTime PossibleDate = new DateTime(appointment.Year, appointment.Month, appointment.Day,appointment.Hour, 0,0);
            foreach(BookedAppointment val in query){
                DateTime existingAppointment = new DateTime(val.Year, val.Month, val.Day,val.Hour, 0,0);
                if((DateTime.Compare(existingAppointment,PossibleDate) == 0) || val.Esthetician.Equals(appointment.Esthetician)){
                    return false;
                }
            }
            return true;
        }

        public void ScheduleAppointment(BookedAppointment appointment){
            //Find the client where the ID matches the ClientId/EstheticianID of the BookedAppointment
            var client = db.Client.FirstOrDefault(c => c.ID == appointment.ClientId);
            var esthetician = db.Esthetician.FirstOrDefault(e => e.ID == appointment.EstheticianId);
             

            if (client == null || esthetician == null)
                throw new Exception("Client or Esthetician not found.");
            appointment.Client = client;
            appointment.Esthetician = esthetician;

            db.BookedAppointment.Add(appointment);

            client.Balance -= 100;

            db.SaveChanges();
        }

        public bool HasExistingAppointment(Client client){
            return db.BookedAppointment.Any(a => a.ClientId == client.ID);
        }



        // public BookedAppointment GetBookedAppointment(Client client){
        //     var query = db.BookedAppointment
        //         .Where(a => a.Client.Username.Equals(client.Username))
        //         .ToList();
        //     if(query.Count == 0){
        //         throw new Exception("They aren't scheduled anywhere");
        //     }

        //     BookedAppointment bookedAppointment = db.BookedAppo 
        //     return db.BookedAppointment;
        // }
    }
}