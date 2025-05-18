namespace tests;
using code;
using Microsoft.EntityFrameworkCore;
using Moq;


[TestClass]
public class TestNailTech {

    [TestMethod]
    public void TestDoService() {
        var resourcesList = new List<Resources>();
        resourcesList.Add(new Resources(12, "Sanitizing Wipes"));
        resourcesList.Add(new Resources(12, "Nail File"));
        resourcesList.Add(new Resources(12, "Red Nail Polish"));
        resourcesList.Add(new Resources(12, "Green Nail Polish"));
        resourcesList.Add(new Resources(12, "Blue Nail Polish"));
        resourcesList.Add(new Resources(12, "Acrylic Powder"));

        var data = resourcesList.AsQueryable();

        var mockSet = new Mock<DbSet<Resources>>();
        mockSet.As<IQueryable<Resources>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        var mockContext = new Mock<SalonContext>();
        mockContext.Setup(m => m.Resources).Returns(mockSet.Object);

        var nailTech = new NailTech("Nail", "Tech", "username", "password", mockContext.Object);
        nailTech.Colour = "Red Nail Polish";
        nailTech.Type = "Acrylic";

        ResourceManager rm = new ResourceManager(mockContext.Object);

        nailTech.DoService(rm);

        // https://documentation.help/Moq/121DDFF0.htm
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
        Assert.AreEqual(10, resourcesList[0].count);
        Assert.AreEqual(11, resourcesList[1].count);
        Assert.AreEqual(12, resourcesList[2].count);
        Assert.AreEqual(12, resourcesList[3].count);
        Assert.AreEqual(12, resourcesList[4].count);
        Assert.AreEqual(12, resourcesList[5].count);
    }

    [TestMethod]
    public void TestRestock() {
        var resourcesList = new List<Resources>();
        resourcesList.Add(new Resources(1, "Sanitizing Wipes"));
        resourcesList.Add(new Resources(1, "Nail File"));
        resourcesList.Add(new Resources(1, "Red Nail Polish"));
        resourcesList.Add(new Resources(1, "Green Nail Polish"));
        resourcesList.Add(new Resources(1, "Blue Nail Polish"));
        resourcesList.Add(new Resources(1, "Acrylic Powder"));

        var data = resourcesList.AsQueryable();

        var mockSet = new Mock<DbSet<Resources>>();
        mockSet.As<IQueryable<Resources>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        var mockContext = new Mock<SalonContext>();
        mockContext.Setup(m => m.Resources).Returns(mockSet.Object);

        var nailTech = new NailTech("Nail", "Tech", "username", "password", mockContext.Object);

        ResourceManager rm = new ResourceManager(mockContext.Object);

        nailTech.Restock(rm);

        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(6));
        Assert.AreEqual(41, resourcesList[0].count);
        Assert.AreEqual(21, resourcesList[1].count);
        Assert.AreEqual(6, resourcesList[2].count);
        Assert.AreEqual(6, resourcesList[3].count);
        Assert.AreEqual(6, resourcesList[4].count);
        Assert.AreEqual(2, resourcesList[5].count);
    }

    [TestMethod]
    public void TestShowCalendar() {
        var mockContext = new Mock<SalonContext>();
        NailTech nailtech = new NailTech("Nail", "Tech", "username", "password", mockContext.Object);
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        BookedAppointment testappointment = new BookedAppointment(21, 5, 2025, 4, client, nailtech, "green acrylics");
        nailtech.Appointments.Add(testappointment);

        String expected = "Fname Lname's Appointment on 21/5/2025 at 4, with Nail Tech: green acrylics\n";
        Assert.AreEqual(expected, nailtech.ShowCalendar());
    }

    [TestMethod]
    public void TestModifyCalendar() {
        var mockContext = new Mock<SalonContext>();
        NailTech nailtech = new NailTech("Nail", "Tech", "username", "password", mockContext.Object);
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        nailtech.ModifyCalendar(19, 6, 2025, 12, client, "red acrylics");
        BookedAppointment newApt = nailtech.Appointments[0];

        Assert.AreEqual(19, newApt.Day);
        Assert.AreEqual(6, newApt.Month);
        Assert.AreEqual(2025, newApt.Year);
        Assert.AreEqual(12, newApt.Hour);
        Assert.AreEqual(client, newApt.Client);
        Assert.AreEqual(nailtech, newApt.Esthetician);
        Assert.AreEqual("red acrylics", newApt.Detail);
    }
}


[TestClass]
public class TestLashTech {

    [TestMethod]
    public void TestDoService() {
        var resourcesList = new List<Resources>();
        resourcesList.Add(new Resources(12, "Sanitizing Wipes"));
        resourcesList.Add(new Resources(12, "Eye Tape"));
        resourcesList.Add(new Resources(12, "Wispy Lashes"));
        resourcesList.Add(new Resources(12, "Bold Lashes"));
        resourcesList.Add(new Resources(12, "Lash Glue"));

        var data = resourcesList.AsQueryable();

        var mockSet = new Mock<DbSet<Resources>>();
        mockSet.As<IQueryable<Resources>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        var mockContext = new Mock<SalonContext>();
        mockContext.Setup(m => m.Resources).Returns(mockSet.Object);

        var lashTech = new LashTech("Lash", "Tech", "username", "password", mockContext.Object);
        lashTech.Type = "Wispy Lashes";

        ResourceManager rm = new ResourceManager(mockContext.Object);

        lashTech.DoService(rm);

        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
        Assert.AreEqual(10, resourcesList[0].count);
        Assert.AreEqual(10, resourcesList[1].count);
        Assert.AreEqual(12, resourcesList[2].count);
        Assert.AreEqual(12, resourcesList[3].count);
        Assert.AreEqual(12, resourcesList[4].count);
    }

    [TestMethod]
    public void TestRestock() {
        var resourcesList = new List<Resources>();
        resourcesList.Add(new Resources(1, "Sanitizing Wipes"));
        resourcesList.Add(new Resources(1, "Eye Tape"));
        resourcesList.Add(new Resources(1, "Wispy Lashes"));
        resourcesList.Add(new Resources(1, "Bold Lashes"));
        resourcesList.Add(new Resources(1, "Lash Glue"));

        var data = resourcesList.AsQueryable();

        var mockSet = new Mock<DbSet<Resources>>();
        mockSet.As<IQueryable<Resources>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Resources>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        var mockContext = new Mock<SalonContext>();
        mockContext.Setup(m => m.Resources).Returns(mockSet.Object);

        var lashTech = new LashTech("Lash", "Tech", "username", "password", mockContext.Object);

        ResourceManager rm = new ResourceManager(mockContext.Object);

        lashTech.Restock(rm);

        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(5));
        Assert.AreEqual(41, resourcesList[0].count);
        Assert.AreEqual(41, resourcesList[1].count);
        Assert.AreEqual(4, resourcesList[2].count);
        Assert.AreEqual(4, resourcesList[3].count);
        Assert.AreEqual(6, resourcesList[4].count);
    }

    [TestMethod]
    public void TestShowCalendar() {
        var mockContext = new Mock<SalonContext>();
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password", mockContext.Object);
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        BookedAppointment testappointment = new BookedAppointment(27, 9, 2025, 2, client, lashtech, "lash extensions");
        lashtech.Appointments.Add(testappointment);

        String expected = "Fname Lname's Appointment on 27/9/2025 at 2, with Lash Tech: lash extensions\n";
        Assert.AreEqual(expected, lashtech.ShowCalendar());
    }

    [TestMethod]
    public void TestModifyCalendar() {
        var mockContext = new Mock<SalonContext>();
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password", mockContext.Object);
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
        var mockContext = new Mock<SalonContext>();
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password", mockContext.Object);
        Client client = new Client("Fname", "Lname", "username", "password", null,0);

        BookedAppointment testappointment = new BookedAppointment(2, 10, 2025, 1, client, lashtech, "lash extensions");
        client.BookedAppointment = testappointment;

        String expected = "Fname Lname's lash extensions: \n on 2/10/2025 at 1 with Lash Tech";
        Assert.AreEqual(expected, client.ShowCalendar());
    }


    [TestMethod]
    public void TestShowCalendarWhenNull() {
        var mockContext = new Mock<SalonContext>();
        LashTech lashtech = new LashTech("Lash", "Tech", "username", "password", mockContext.Object);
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
            var mockContext = new Mock<SalonContext>();
            NailTech nailtech = new NailTech("Jane", "Doe", "username", "password", mockContext.Object);
            String Detail = "nail appointment for almond shaped acrylics";
            //that is a valid date in the future
            BookedAppointment ValidDate= new BookedAppointment( 16, 6, 2025,3,client,nailtech, Detail );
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
            var mockContext = new Mock<SalonContext>();
            NailTech nailtech = new NailTech("Jane", "Doe", "username", "password", mockContext.Object);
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
            var mockContext = new Mock<SalonContext>();
            NailTech nailtech = new NailTech("Jane", "Doe", "username", "password", mockContext.Object);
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
    public void ResourceManagerTestUse()
    {
        // // Arrange
        // var mockSet = new Mock<DbSet<Resources>>();
        // var mockContext = new Mock<SalonContext>();
        // mockContext.Setup(m => m.Resources).Returns(mockSet.Object);
        // var service = new ResourceManager(mockContext.Object);
        // var listresources = new List<Resources>();
        // listresources.Add(new Resources(3, "Lash Glue"));
        // listresources.Add(new Resources(2, "Sanitizing Wipes"));
        // listresources.Add(new Resources(1, "Nail File"));
        // var data = listresources.AsQueryable();
        // mockSet.As<IQueryable<Resources>>().Setup(m=>m.Provider).Returns(data.Provider);
        // mockSet.As<IQueryable<Resources>>().Setup(m=>m.Expression).Returns(data.Expression);
        // mockSet.As<IQueryable<Resources>>().Setup(m=>m.ElementType).Returns(data.ElementType);
        // mockSet.As<IQueryable<Resources>>().Setup(m=>m.GetEnumerator()).Returns(data.GetEnumerator());

        // // Act
        // foreach (Resources r in listresources){
        //     service.AddResource(r.type,r.count);
        // }

        // // Assert
        // mockSet.Verify(m => m.Add(It.IsAny<Resources>()), Times.Once);
        // mockContext.Verify(m => m.SaveChanges(), Times.Once);
    }

    [TestMethod]

    public void UserManagerLogin(){
        //arrange
        var mockEsthetician = new Mock<DbSet<Esthetician>>();
        var mockClient = new Mock<DbSet<Client>>();
        var mockContext = new Mock<SalonContext>();

        var clients = new List<Client>();
        var estheticians = new List<Esthetician>();

        clients.Add(new Client("this", "is_not", "a_real", "person",null,0));
        clients.Add(new Client("Fname", "Lname", "username", "password", null,0));
        
        estheticians.Add(new LashTech("this", "is_not", "a_real", "person",null));
        estheticians.Add(new NailTech("Fname", "Lname", "username", "password",null));

        var service = new UserManager(mockContext.Object);
        Client client = new Client("Fname", "Lname", "username", "password", null,0);
        LashTech staff = new LashTech("this", "is_not", "a_real", "person", null);
        
        var clientData = clients.AsQueryable();
        mockClient.As<IQueryable<Client>>().Setup(m=>m.Provider).Returns(clientData.Provider);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.Expression).Returns(clientData.Expression);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.ElementType).Returns(clientData.ElementType);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.GetEnumerator()).Returns(clientData.GetEnumerator());

        var estData = estheticians.AsQueryable();
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.Provider).Returns(estData.Provider);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.Expression).Returns(estData.Expression);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.ElementType).Returns(estData.ElementType);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.GetEnumerator()).Returns(estData.GetEnumerator());

        mockContext.Setup(m => m.Client).Returns(mockClient.Object);
        mockContext.Setup(m => m.Esthetician).Returns(mockEsthetician.Object);

        //act
        User clientResult = service.Login(client.Username, client.Password);
        //User staffResult = service.Login(staff.Username, staff.Password);
        //assert
        Assert.AreEqual(clientResult.Username,client.Username);
        Assert.AreEqual(clientResult.Password,client.Password);
        //Assert.AreEqual(staffResult.Username,staff.Username);
        //Assert.AreEqual(staffResult.Password,staff.Password);
        
    }


    [TestMethod]

    public void UserManagerSignup(){

        //arrange
        var mockEsthetician = new Mock<DbSet<Esthetician>>();
        var mockClient = new Mock<DbSet<Client>>();
        var mockContext = new Mock<SalonContext>();

        var clients = new List<Client>();
        var estheticians = new List<Esthetician>();

        clients.Add(new Client("this", "is_not", "a_real", "person",null,0));
        
        estheticians.Add(new LashTech("this", "is_not", "a_real", "person",null));
        estheticians.Add(new NailTech("Fname", "Lname", "username", "password",null));

        var service = new UserManager(mockContext.Object);
        Client client = new Client("Fname", "Lname", "username", "password", null,0);
        LashTech staff = new LashTech("this", "is_not", "a_real", "person", null);
        
        var clientData = clients.AsQueryable();
        mockClient.As<IQueryable<Client>>().Setup(m=>m.Provider).Returns(clientData.Provider);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.Expression).Returns(clientData.Expression);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.ElementType).Returns(clientData.ElementType);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.GetEnumerator()).Returns(clientData.GetEnumerator());

        var estData = estheticians.AsQueryable();
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.Provider).Returns(estData.Provider);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.Expression).Returns(estData.Expression);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.ElementType).Returns(estData.ElementType);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.GetEnumerator()).Returns(estData.GetEnumerator());

        mockContext.Setup(m => m.Client).Returns(mockClient.Object);
        mockContext.Setup(m => m.Esthetician).Returns(mockEsthetician.Object);
        
        //act
        service.SignUp(client);
        //assert
        mockClient.Verify(m => m.Add(It.IsAny<Client>()), Times.Once);
        mockContext.Verify(m => m.SaveChanges(), Times.Once);

    }


    [TestMethod]
    public void UserManagerDeleteUser(){
        //arrange
        var mockEsthetician = new Mock<DbSet<Esthetician>>();
        var mockClient = new Mock<DbSet<Client>>();
        var mockAppointment = new Mock<DbSet<BookedAppointment>>();
        var mockContext = new Mock<SalonContext>();

        var clients = new List<Client>();
        var estheticians = new List<Esthetician>();
        var BookedAppointments = new List<BookedAppointment>();

        clients.Add(new Client("this", "is_not", "a_real", "person",null,0));
        
        estheticians.Add(new NailTech("this", "is_not", "a_real", "person",null));

        BookedAppointments.Add(new BookedAppointment(16, 6, 2025, 3, clients[0], estheticians[0], "nail appointment for almond shaped acrylics"));
       
        var service = new UserManager(mockContext.Object);
            
        Client client = new Client("this", "is_not", "a_real", "person",null,0);
        NailTech staff = new NailTech("this", "is_not", "a_real", "person", null);
        String Detail = "nail appointment for almond shaped acrylics";    
        BookedAppointment appointment= new BookedAppointment( 16, 6, 2025,3,client,staff,Detail);
        client.BookedAppointment = appointment;
        staff.Appointments.Add(appointment);

        var clientData = clients.AsQueryable();
        mockClient.As<IQueryable<Client>>().Setup(m=>m.Provider).Returns(clientData.Provider);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.Expression).Returns(clientData.Expression);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.ElementType).Returns(clientData.ElementType);
        mockClient.As<IQueryable<Client>>().Setup(m=>m.GetEnumerator()).Returns(clientData.GetEnumerator());
        
        var estData = estheticians.AsQueryable();
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.Provider).Returns(estData.Provider);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.Expression).Returns(estData.Expression);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.ElementType).Returns(estData.ElementType);
        mockEsthetician.As<IQueryable<Esthetician>>().Setup(m=>m.GetEnumerator()).Returns(estData.GetEnumerator());

        var appData = BookedAppointments.AsQueryable();
        mockAppointment.As<IQueryable<BookedAppointment>>().Setup(m=>m.Provider).Returns(appData.Provider);
        mockAppointment.As<IQueryable<BookedAppointment>>().Setup(m=>m.Expression).Returns(appData.Expression);
        mockAppointment.As<IQueryable<BookedAppointment>>().Setup(m=>m.ElementType).Returns(appData.ElementType);
        mockAppointment.As<IQueryable<BookedAppointment>>().Setup(m=>m.GetEnumerator()).Returns(appData.GetEnumerator());

        mockContext.Setup(m => m.Client).Returns(mockClient.Object);
        mockContext.Setup(m => m.Esthetician).Returns(mockEsthetician.Object);
        mockContext.Setup(m => m.BookedAppointment).Returns(mockAppointment.Object);
        
        //act
        service.DeleteUser(client);
        //assert
        mockContext.Verify(m => m.RemoveRange(It.IsAny<IEnumerable<Client>>()), Times.Once);
        mockContext.Verify(m => m.RemoveRange(It.IsAny<IEnumerable<Esthetician>>()), Times.Once);
        mockContext.Verify(m => m.RemoveRange(It.IsAny<IEnumerable<BookedAppointment>>()), Times.Exactly(2));
        mockContext.Verify(m => m.SaveChanges(), Times.Once);
    }
    
}  