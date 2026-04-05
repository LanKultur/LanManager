using LanManager.Data.DTOs.Attendees;
using System.Text.Json;

namespace LanManager.CrewApp.Views;

public partial class LastScannedAttendee : ContentPage
{
	AttendeeDto? Attendee { get; set; } = null;

	public LastScannedAttendee()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
	{
		base.OnAppearing();

		var lastAttendeeString = await SecureStorage.GetAsync("attendee");
		Attendee = JsonSerializer.Deserialize<AttendeeDto>(lastAttendeeString ?? "");
		headerName.Text = Attendee?.Name + " " + (Attendee?.RegisteredLeaving.HasValue ?? false ? "Forlater bygget" : "Kommer inn døren");
	}
}