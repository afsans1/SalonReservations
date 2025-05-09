namespace code {
    public class BookedAppointment{
        public int ID { get; set; }
        public int ClientId { get; set; }
        public int EstheticianId { get; set; }

        public int Day{get;set;}
        public int Month{get;set;}
        public int Year{get;set;}
        public int Hour{get;set;}
        public Client Client{get;set;}
        public Esthetician Esthetician{get;set;}
        public String Detail{get;set;}

        

        public BookedAppointment(){}
        
        public BookedAppointment(int Day, int Month, int Year,int Hour,Client Client,Esthetician Esthetician,String Detail ){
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
            if(Hour<=24 && Hour>0){
                this.Hour = Hour;
            }
            this.Client = Client;
            this.Esthetician = Esthetician;
            this.Detail = Detail;
            //if the ints they inputted are invalid they would be defaulted to 0 which isnt allowed
            if(this.Day==0||this.Month==0||this.Year==0||this.Hour==0){
                throw new ArgumentException("Invalid date!");
            }     
            //converting the ints defining the date to a DateTime data type to make sure it is a future date and not a for today or the past
            //found this here:https://stackoverflow.com/questions/16208671/how-to-convert-int-into-time-in-c
            DateTime appointment = new DateTime(this.Year, this.Month,this.Day,this.Hour,0,0);
            DateTime currentDate = DateTime.Today;
            if (appointment<currentDate){
                throw new ArgumentException("You cannot make an appointment on this date");
            }
        }
        //equals method
        public override bool Equals(object obj){
            var item = obj as BookedAppointment;
            if (item == null){
                return false;
            }
            return this.ID.Equals(item.ID) && this.ClientId.Equals(item.ClientId) && this.EstheticianId.Equals(item.EstheticianId)&& this.Day.Equals(item.Day)&& 
            this.Month.Equals(item.Month)&& this.Year.Equals(item.Year)&& this.Hour.Equals(item.Hour)&& this.Client.Equals(item.Client)&& 
            this.Esthetician.Equals(item.Esthetician)&& this.Detail.Equals(item.Detail); 

        }

    }
}