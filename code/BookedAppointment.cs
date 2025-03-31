namespace code {
    public class BookedAppointment{
        public int Day{get;set;}
        public int Month{get;set;}
        public int Year{get;set;}
        public Client Client{get;set;}
        public Esthetician Esthetician{get;set;}
        public String Detail{get;set;}
        
        public BookedAppointment(int Day, int Month, int Year,Client Client,Esthetician Esthetician,String Detail ){
            if (Month>=1 && Month<=12){
                this.Month = Month;    
            }
            //making sure they pick a day that is corresponding with the amount of days within each month (Feb has 28 days so Day has to == {1,28})
            if (Month == 2 && Day>=1 && Day<=28){
                this.Day = Day;
            }
            if (Month == 4 || Month == 6||Month == 9  ||Month == 11  && Day>=1 && Day<=30){
                this.Day = Day;
            }
            if (Month == 1 || Month == 3||Month == 5  ||Month == 7||Month==8||Month==10||Month==12 && Day>=1 && Day<=31){
                this.Day = Day;
            }
            if (Year>=2025){
                this.Year = Year;
            }
            this.Client = Client;
            this.Esthetician = Esthetician;
            this.Detail = Detail;
        }

        //public CreateAppointment(){//add to database}
        //public DeleteAppointment(){//rm from database}
        
    }
}