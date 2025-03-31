namespace tests;
using code;
[TestClass]
public class TestEsthetician
{

    //Test the showCalendar()
    //Test the DoService() -- check fields in database
    //Test the ModifyCalendar()
    [TestMethod]
    public void TestMethod1()
    {
    }
}

[TestClass]
public class TestNailTech
{

    //Test the showCalendar()
    //Test the DoService() -- check fields in database
    //Test the ModifyCalendar()
    [TestMethod]
    public void TestMethod1()
    {
    }
}

[TestClass]
public class TestLashTech
{

    //Test the showCalendar()
    //Test the DoService() -- check fields in database
    //Test the ModifyCalendar()
    [TestMethod]
    public void TestMethod1()
    {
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
public class TestClient
{

    //Test the CancelBooked()
    //Test the BookedAppointment field
    //Test the ShowCalendar()
    [TestMethod]
    public void TestMethod1()
    {
    }
}
[TestClass]
public class TestBookedAppointment
{

<<<<<<< HEAD
    //Test the CreateAppointment()
    //Test the DeleteAppointment()
    [TestMethod]
    // public void ValidDate(){
    //     BookedAppointment ValidDate= new BookedAppointment(int 1, int 1, int 2025,Client Client,Esthetician Esthetician,String Detail );
    // }

    public void InValidDate(){
    }
}
=======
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
>>>>>>> ac7e3c6a361f2cadbe553bd1be40f67beae477eb
