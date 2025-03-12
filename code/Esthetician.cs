public abstract Esthetician : User{
    public SanitizingWipes SanitizingWipes;
    public Calendar Calendar;
    abstract void DoService();
    abstract void ShowCalendar();
    abstract void ModifyCalendar();

}