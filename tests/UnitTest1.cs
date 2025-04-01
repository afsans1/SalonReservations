namespace tests;
using code;

[TestClass]
public class TestNailTech {

    //Test the DoService() -- check fields in database, tbd later

    [TestMethod]
    public void TestShowCalendar() {
        LashTech lashtech = new LashTech("Lash", "Tech");
        Client client = new Client("Fname", "Lname", null);

        BookedAppointment testappointment = new BookedAppointment(19, 4, 2025, client, lashtech, "lash extension appointment");
        lashtech.Appointments.add(testappointment);

        

    }

    [TestMethod]
    public void TestModifyCalendar() {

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
