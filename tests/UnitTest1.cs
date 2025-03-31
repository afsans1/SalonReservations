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

    [TestMethod]
    public void ValidDate(){
        Client client = null;
        NailTech nailtech = new NailTech("Jane", "Doe");
        String Detail = "nail appointment for almond shaped acrylics";
        BookedAppointment ValidDate= new BookedAppointment( 1, 1, 2025,client,nailtech, Detail );
        Assert.AreNotEqual();
    }

    public void InValidDate(){
    }
}