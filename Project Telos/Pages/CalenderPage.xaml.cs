using System.Collections.ObjectModel;
using Project_Telos.Models;
using Project_Telos.Data;
using Microsoft.Maui.ApplicationModel;

namespace Project_Telos.Pages;

public partial class CalenderPage : ContentPage
{
    readonly ObservableCollection<CalenderItem> Calender = new ObservableCollection<CalenderItem>();
    readonly GoogleCalendarService _googleService = new GoogleCalendarService();

    public CalenderPage()
	{
		InitializeComponent();
        CalendarCollectionView.ItemsSource = Calender;
    }
    public async void inputCal(object sender, EventArgs e)
    {
        try
        {
            CalBttn.IsEnabled = false;
            var events = await _googleService.GetUpcomingEventsAsync();
            LoadCalender(events);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Calendar Error", ex.Message, "OK");
        }

        CalBttn.IsEnabled = true;
    }
    public void LoadCalender(IEnumerable<CalenderItem> item)
    {
        Calender.Clear();
        if (item == null) return;
        foreach (var x in item)
        {
          Calender.Add(x);
        }
    }

    public void AddToCalender(CalenderItem item)
    {
        if (item == null) return;
        Calender.Add(item);
    }
}