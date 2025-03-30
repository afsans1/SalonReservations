public class BookedAppointment{
    public int Day{get;set;}
    public int Month{get;set;}
    public int Year{get;set;}
    public Client Client{get;set;}
    public Esthetician Esthetician{get;set;}
    public String Detail{get;set;}
    
    public BookedAppointment(int Day, int Month, int Year,Client Client,Esthetician Esthetician,String Detail ){
        this.Month = Month;
        this.Day = Day;
        this.Year = Year;
        this.Client = Client;
        this.Esthetician = Esthetician;
        this.Detail = Detail;
    }

    //public CreateAppointment(){//add to database}
    //public DeleteAppointment(){//rm from database}
    

}