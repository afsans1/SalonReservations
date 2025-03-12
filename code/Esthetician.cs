public abstract Esthetician : User{
    public SanitizingWipes SanitizingWipes;
    public Calendar Calendar;
    override void Login();
    override void Logout();
    override void EncryptPassword();

    abstract void DoService();
    abstract void ShowCalendar();
    abstract void ModifyCalendar();

}