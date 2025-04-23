namespace tests;
using code;
using Microsoft.EntityFrameworkCore;
using Moq;

[TestClass]
public class TestNailTech {

    //Test the DoService() -- check fields in database, tbd later

    [TestMethod]
    public void TestShowCalendar() {
        NailTech nailtech = new NailTech("Nail", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        BookedAppointment testappointment = new BookedAppointment(21, 5, 2025, 4, client, nailtech, "green acrylics");
        nailtech.Appointments.Add(testappointment);

        String expected = "Fname Lname's Appointment on 21/5/2025 at 4, with Nail Tech: green acrylics\n";
        Assert.AreEqual(expected, nailtech.ShowCalendar());
    }

    [TestMethod]
    public void TestModifyCalendar() {
        NailTech nailtech = new NailTech("Nail", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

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

    //Test the DoService() -- check fields in database, tbd later

    [TestMethod]
    public void TestShowCalendar() {
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        BookedAppointment testappointment = new BookedAppointment(27, 9, 2025, 2, client, lashtech, "lash extensions");
        lashtech.Appointments.Add(testappointment);

        String expected = "Fname Lname's Appointment on 27/9/2025 at 2, with Lash Tech: lash extensions\n";
        Assert.AreEqual(expected, lashtech.ShowCalendar());
    }

    [TestMethod]
    public void TestModifyCalendar() {
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        lashtech.ModifyCalendar(13, 7, 2025, 5, client, "lash extensions");
        BookedAppointment newApt = lashtech.Appointments[0];

        Assert.AreEqual(13, newApt.Day);
        Assert.AreEqual(7, newApt.Month);
        Assert.AreEqual(2025, newApt.Year);
        Assert.AreEqual(5, newApt.Hour);
        Assert.AreEqual(client, newApt.Client);
        Assert.AreEqual(lashtech, newApt.Esthetician);
        Assert.AreEqual("lash extensions", newApt.Detail);
    }
}


[TestClass]
public class TestClient {

    [TestMethod]
    public void TestShowCalendar() {
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        BookedAppointment testappointment = new BookedAppointment(2, 10, 2025, 1, client, lashtech, "lash extensions");
        client.BookedAppointment = testappointment;

        String expected = "Fname Lname's lash extensions: \n on 2/10/2025 at 1 with Lash Tech";
        Assert.AreEqual(expected, client.ShowCalendar());
    }

    [TestMethod]
    public void TestShowCalendarWhenNull() {
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password");
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        String expected = "You have no appointment scheduled!";
        Assert.AreEqual(expected, client.ShowCalendar());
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
            NailTech nailtech = new NailTech("Jane", "Doe", "username", "password");
            String Detail = "nail appointment for almond shaped acrylics";
            //that is a valid date in the future
            BookedAppointment ValidDate= new BookedAppointment( 16, 4, 2026,3,client,nailtech, Detail );
            CorrectDate = true;
        }catch(Exception e){
            //do nothing
        }
        Assert.AreEqual(true, CorrectDate);
    }

    [TestMethod]
    public void InValidDate(){
        Boolean CorrectDate = false;
        try{
            Client client = null;
            NailTech nailtech = new NailTech("Jane", "Doe", "username", "password");
            String Detail = "nail appointment for almond shaped acrylics";
            //there are 30 days in june not 31
            BookedAppointment ValidDate= new BookedAppointment( 31 , 6, 2025,3,client,nailtech, Detail );
            CorrectDate = true;
        }catch(Exception e){
            //do nothing
        }
        Assert.AreEqual(false, CorrectDate);
    }
    
    [TestMethod]
    public void InValidPastDate(){
        Boolean CorrectDate = false;
        try{
            Client client = null;
            NailTech nailtech = new NailTech("Jane", "Doe", "username", "password");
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
[TestClass]
public class TestDataBase{
    [TestMethod]
    public void ModifyCalendar_AddsAppointmentAndSaves()
    {
        // Arrange
        var mockSet = new Mock<DbSet<BookedAppointment>>();
        var mockContext = new Mock<SalonContext>();
        mockContext.Setup(m => m.BookedAppointment).Returns(mockSet.Object);

        var service = new LashTech(mockContext.Object);
        var client = new Client();
        var esthetician = new LashTech();

        // Act
        service.ModifyCalendar(10, 5, 2025, 13, client, "fill");

        // Assert
        mockSet.Verify(m => m.Add(It.IsAny<BookedAppointment>()), Times.Once);
        mockContext.Verify(m => m.SaveChanges(), Times.Once);
    }

}
