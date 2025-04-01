namespace tests;
using code;

[TestClass]
public class TestNailTech {

    //Test the DoService() -- check fields in database, tbd later

    [TestMethod]
    public void TestShowCalendar() {
        NailTech nailtech = new NailTech("Nail", "Tech");
        Client client = new Client("Fname", "Lname", null);

        BookedAppointment testappointment = new BookedAppointment(21, 5, 2025, 4, client, nailtech, "green acrylics");
        nailtech.Appointments.Add(testappointment);

        BookedAppointment newApt = nailtech.Appointments[0];

        Assert.AreEqual(21, newApt.Day);
        Assert.AreEqual(5, newApt.Month);
        Assert.AreEqual(2025, newApt.Year);
        Assert.AreEqual(4, newApt.Hour);
        Assert.AreEqual(client, newApt.Client);
        Assert.AreEqual(nailtech, newApt.Esthetician);
        Assert.AreEqual("green acrylics", newApt.Detail);
    }

    [TestMethod]
    public void TestModifyCalendar() {
        NailTech nailtech = new NailTech("Nail", "Tech");
        Client client = new Client("Fname", "Lname", null);

        nailtech.ModifyCalendar(19, 4, 2025, 12, client, "red acrylics");
        BookedAppointment newApt = nailtech.Appointments[0];

        Assert.AreEqual(19, newApt.Day);
        Assert.AreEqual(4, newApt.Month);
        Assert.AreEqual(2025, newApt.Year);
        Assert.AreEqual(12, newApt.Hour);
        Assert.AreEqual(client, newApt.Client);
        Assert.AreEqual(nailtech, newApt.Esthetician);
        Assert.AreEqual("red acrylics", newApt.Detail);
    }
}

[TestClass]
public class TestLashTech {

    //Test the showCalendar()
    //Test the DoService() -- check fields in database, tbd later
    //Test the ModifyCalendar()
    [TestMethod]
    public void TestShowCalendar() {

    }

    [TestMethod]
    public void TestModifyCalendar() {

    }
}

[TestClass]
public class TestUser
{

    //Test the fetch for the Calendar
    //Test the Login()
    //Test the Logout()
    //Test the EncryptPassword()
    [TestMethod]
    public void TestMethod1()
    {
    }
}

[TestClass]
public class TestClient {

    //Test the BookedAppointment field
    //Test the ShowCalendar()
    [TestMethod]
    public void TestBookedAppointment() {

    }

    [TestMethod]
    public void TestShowCalendar() {

    }
}

[TestClass]
public class TestBookedAppointment
{

    [TestMethod]
    public void ValidDate(){
        Boolean CorrectDate = false;
        try{
            Client client = null;
            NailTech nailtech = new NailTech("Jane", "Doe");
            String Detail = "nail appointment for almond shaped acrylics";
            //that is a valid date in the future
            BookedAppointment ValidDate= new BookedAppointment( 16, 4, 2025,3,client,nailtech, Detail );
            CorrectDate = true;
        }catch(Exception e){
            //do nothing
        }
        Assert.AreEqual(true, CorrectDate);
    }

    public void InValidDate(){
        Boolean CorrectDate = false;
        try{
            Client client = null;
            NailTech nailtech = new NailTech("Jane", "Doe");
            String Detail = "nail appointment for almond shaped acrylics";
            //there are 30 days in june not 31
            BookedAppointment ValidDate= new BookedAppointment( 31, 6, 2025,3,client,nailtech, Detail );
            CorrectDate = true;
        }catch(Exception e){
            //do nothing
        }
        Assert.AreEqual(false, CorrectDate);
    }

    public void InValidPastDate(){
        Boolean CorrectDate = false;
        try{
            Client client = null;
            NailTech nailtech = new NailTech("Jane", "Doe");
            String Detail = "nail appointment for almond shaped acrylics";
            //january first 2025 is in the past
            BookedAppointment ValidDate= new BookedAppointment( 1, 1, 2025,3,client,nailtech, Detail );
            CorrectDate = true;
        }catch(Exception e){
            //do nothing
        }
        Assert.AreEqual(false, CorrectDate);
    }
}
