public class LashTech : Esthetician{
    public Calendar Calendar;
    override void Login();
    override void Logout();
    override void EncryptPassword();

    override void DoService();
    override void ShowCalendar();
    override void ModifyCalendar();
}