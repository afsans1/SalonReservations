public class Logger{

    public string? username {get; set;}
    
    public string? password {get;set;}

    public Logger GetLogger(){
        return new Logger(){
            username = this.username,
            password = this.password
        };
    }
}