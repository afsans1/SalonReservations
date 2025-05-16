using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using code;

namespace SchedulingApp.Views;

public partial class BookAppointmentView : UserControl {
    public BookAppointmentView() {
        InitializeComponent();
        var today = DateTime.Today;
        calendar.DisplayDateStart = today;
        calendar.DisplayDateEnd = today.AddDays(365);
        calendar.BlackoutDates.Add(
            new CalendarDateRange( today, today));
    }

}
