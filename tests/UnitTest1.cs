// namespace tests;
// using code;

// [TestClass]
// public class TestNailTech {

//     //Test the DoService() -- check fields in database, tbd later

<<<<<<< HEAD
    [TestMethod]
    public void TestShowCalendar() {
        NailTech nailtech = new NailTech("Nail", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null, 0);
=======
//     [TestMethod]
//     public void TestShowCalendar() {
//         NailTech nailtech = new NailTech("Nail", "Tech", "username", "password");
//         Client client = new Client("Fname", "Lname", "username", "password", null);
>>>>>>> 2c01dc3c6196487f8a3706c80224cd86c32e30fc

//         BookedAppointment testappointment = new BookedAppointment(21, 5, 2025, 4, client, nailtech, "green acrylics");
//         nailtech.Appointments.Add(testappointment);

//         String expected = "Fname Lname's Appointment on 21/5/2025 at 4, with Nail Tech: green acrylics\n";
//         Assert.AreEqual(expected, nailtech.ShowCalendar());
//     }

<<<<<<< HEAD
    [TestMethod]
    public void TestModifyCalendar() {
        NailTech nailtech = new NailTech("Nail", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null, 0);
=======
//     [TestMethod]
//     public void TestModifyCalendar() {
//         NailTech nailtech = new NailTech("Nail", "Tech", "username", "password");
//         Client client = new Client("Fname", "Lname", "username", "password", null);
>>>>>>> 2c01dc3c6196487f8a3706c80224cd86c32e30fc

//         nailtech.ModifyCalendar(19, 4, 2025, 12, client, "red acrylics");
//         BookedAppointment newApt = nailtech.Appointments[0];

//         Assert.AreEqual(19, newApt.Day);
//         Assert.AreEqual(4, newApt.Month);
//         Assert.AreEqual(2025, newApt.Year);
//         Assert.AreEqual(12, newApt.Hour);
//         Assert.AreEqual(client, newApt.Client);
//         Assert.AreEqual(nailtech, newApt.Esthetician);
//         Assert.AreEqual("red acrylics", newApt.Detail);
//     }
// }

// [TestClass]
// public class TestLashTech {

//     //Test the DoService() -- check fields in database, tbd later

<<<<<<< HEAD
    [TestMethod]
    public void TestShowCalendar() {
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null, 0);
=======
//     [TestMethod]
//     public void TestShowCalendar() {
//         LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
//         Client client = new Client("Fname", "Lname", "username", "password", null);
>>>>>>> 2c01dc3c6196487f8a3706c80224cd86c32e30fc

//         BookedAppointment testappointment = new BookedAppointment(27, 9, 2025, 2, client, lashtech, "lash extensions");
//         lashtech.Appointments.Add(testappointment);

//         String expected = "Fname Lname's Appointment on 27/9/2025 at 2, with Lash Tech: lash extensions\n";
//         Assert.AreEqual(expected, lashtech.ShowCalendar());
//     }

<<<<<<< HEAD
    [TestMethod]
    public void TestModifyCalendar() {
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null, 0);
=======
//     [TestMethod]
//     public void TestModifyCalendar() {
//         LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
//         Client client = new Client("Fname", "Lname", "username", "password", null);
>>>>>>> 2c01dc3c6196487f8a3706c80224cd86c32e30fc

//         lashtech.ModifyCalendar(13, 7, 2025, 5, client, "lash extensions");
//         BookedAppointment newApt = lashtech.Appointments[0];

//         Assert.AreEqual(13, newApt.Day);
//         Assert.AreEqual(7, newApt.Month);
//         Assert.AreEqual(2025, newApt.Year);
//         Assert.AreEqual(5, newApt.Hour);
//         Assert.AreEqual(client, newApt.Client);
//         Assert.AreEqual(lashtech, newApt.Esthetician);
//         Assert.AreEqual("lash extensions", newApt.Detail);
//     }
// }


// [TestClass]
// public class TestClient {

<<<<<<< HEAD
    [TestMethod]
    public void TestShowCalendar() {
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null, 0);
=======
//     [TestMethod]
//     public void TestShowCalendar() {
//         LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
//         Client client = new Client("Fname", "Lname", "username", "password", null);
>>>>>>> 2c01dc3c6196487f8a3706c80224cd86c32e30fc

//         BookedAppointment testappointment = new BookedAppointment(2, 10, 2025, 1, client, lashtech, "lash extensions");
//         client.BookedAppointment = testappointment;

//         String expected = "Fname Lname's lash extensions: \n on 2/10/2025 at 1 with Lash Tech";
//         Assert.AreEqual(expected, client.ShowCalendar());
//     }

<<<<<<< HEAD
    [TestMethod]
    public void TestShowCalendarWhenNull() {
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null, 0);
=======
//     [TestMethod]
//     public void TestShowCalendarWhenNull() {
//         LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
//         Client client = new Client("Fname", "Lname", "username", "password", null);
>>>>>>> 2c01dc3c6196487f8a3706c80224cd86c32e30fc

//         String expected = "You have no appointment scheduled!";
//         Assert.AreEqual(expected, client.ShowCalendar());
//     }
// }

// [TestClass]
// public class TestBookedAppointment
// {

//     [TestMethod]
//     public void ValidDate(){
//         Boolean CorrectDate = false;
//         try{
//             Client client = null;
//             NailTech nailtech = new NailTech("Jane", "Doe", "username", "password");
//             String Detail = "nail appointment for almond shaped acrylics";
//             //that is a valid date in the future
//             BookedAppointment ValidDate= new BookedAppointment( 16, 4, 2025,3,client,nailtech, Detail );
//             CorrectDate = true;
//         }catch(Exception e){
//             //do nothing
//         }
//         Assert.AreEqual(true, CorrectDate);
//     }

//     [TestMethod]
//     public void InValidDate(){
//         Boolean CorrectDate = false;
//         try{
//             Client client = null;
//             NailTech nailtech = new NailTech("Jane", "Doe", "username", "password");
//             String Detail = "nail appointment for almond shaped acrylics";
//             //there are 30 days in june not 31
//             BookedAppointment ValidDate= new BookedAppointment( 31 , 6, 2025,3,client,nailtech, Detail );
//             CorrectDate = true;
//         }catch(Exception e){
//             //do nothing
//         }
//         Assert.AreEqual(false, CorrectDate);
//     }
    
//     [TestMethod]
//     public void InValidPastDate(){
//         Boolean CorrectDate = false;
//         try{
//             Client client = null;
//             NailTech nailtech = new NailTech("Jane", "Doe", "username", "password");
//             String Detail = "nail appointment for almond shaped acrylics";
//             //january first 2025 is in the past
//             BookedAppointment ValidDate= new BookedAppointment( 1, 1, 2025,3,client,nailtech, Detail );
//             CorrectDate = true;
//         }catch(Exception e){
//             //do nothing
//         }
//         Assert.AreEqual(false, CorrectDate);
//     }
// }
