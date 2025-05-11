using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using code;

namespace SchedulingApp.Views;

public partial class BookAppointmentView : UserControl {
    public BookAppointmentView() {
        InitializeComponent();
        var today = DateTime.Today;
        calendar.DisplayDateStart = today.AddDays(-25);
        calendar.DisplayDateEnd = today.AddDays(25);
        calendar.BlackoutDates.Add(
            new CalendarDateRange( today.AddDays(5), today.AddDays(10)));
    }

}
