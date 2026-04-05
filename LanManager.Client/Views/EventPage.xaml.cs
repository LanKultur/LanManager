using LanManager.Client.HttpClients;
using LanManager.Client.Models;
using LanManager.Data.DTOs;

namespace LanManager.Client.Views;

public partial class EventPage : ContentPage
{
	LanManagerHttpClient _httpClient;
	public ClientEventDto[] Events = [];
	public bool IsRefreshing = false;

	public EventPage(LanManagerHttpClient httpClient)
	{
		InitializeComponent();
		_httpClient = httpClient;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await FetchEvents();
    }

    private async Task FetchEvents()
	{
		var currentEventId = await SecureStorage.GetAsync("currentEvent");
		Events = await _httpClient.GetEvents() ?? [];
        foreach (var item in Events.Where(x => !string.IsNullOrEmpty(x.ImageBase64)))
        {
            MemoryStream memoryStream = new(Convert.FromBase64String(item.ImageBase64 ?? ""));
			item.ImageFromBase64 = ImageSource.FromStream(() => memoryStream);
        }
        EventCollection.ItemsSource = Events;
		EventCollection.SelectedItem = Events.FirstOrDefault(x => x.Id.ToString() == currentEventId);
	}

    void OnCollectionViewSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        string? previous = (e.PreviousSelection.FirstOrDefault() as EventDto)?.Id.ToString();
        string? current = (e.CurrentSelection.FirstOrDefault() as EventDto)?.Id.ToString();

		if (previous != current && !string.IsNullOrEmpty(current))
		{
			SecureStorage.SetAsync("current-event", current);
		}

		if (!string.IsNullOrEmpty(current))
		{
			Shell.Current.GoToAsync("///AttendeePage");
		}
    }

}