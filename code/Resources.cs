namespace code {
    public class Resources {
        public int ID{get;set;}
        public int count {get; set;}
        public String type {get; set;}

        public Resources(){}
        public Resources(int count, String type){
            this.count = count;
            this.type = type;
        }
    }
}