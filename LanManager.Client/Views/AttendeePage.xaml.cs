using LanManager.Client.HttpClients;
using LanManager.Client.Models;
using LanManager.Data.DTOs.Attendees;
using Microsoft.AspNetCore.SignalR.Client;
using QRCoder;

namespace LanManager.Client.Views;

public partial class AttendeePage : ContentPage
{
    private LanManagerHttpClient _httpClient;
    private HubConnection _hubConnection;
    public ClientAttendees[] Attendees = [];

    public bool IsRefreshing = false;

    public AttendeePage(LanManagerHttpClient httpClient)
	{
		InitializeComponent();
        _httpClient = httpClient;

        var uri = new Uri((_httpClient.BaseAddress?.OriginalString ?? "") + "/attendee-guard");

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(uri)
            .WithAutomaticReconnect()
            .Build();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await FetchAttendees();
        _hubConnection.On<AttendeeDto>("AttendeeRegisteredAtDoor", (user) =>
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                if (user != null && Attendees.Any(x => x.Id == user.Id))
                {
                    var attendee = Attendees.First(x => x.Id == user.Id);
                    attendee.RegisteredLeaving = user.RegisteredLeaving;
                    attendee.IsRegistered = user.IsRegistered;
                    attendee.RegisteredAtDoor = user.RegisteredAtDoor;

                    await DisplayAlertAsync("Registrert", "Du er registrert!", "Ok");
                }
            });
        });

        await _hubConnection.StartAsync();
    }

    private async Task FetchAttendees()
    {
        var eventId = await SecureStorage.GetAsync("current-event") ?? "";
        Attendees = GenerateQRCodes([.. await _httpClient.GetAttendeesAsync(eventId) ?? []]);

        AttendeeCollection.ItemsSource = Attendees;
    }

    private async void OnFetchAttendeesClicked(object? sender, EventArgs e)
    {
        await FetchAttendees();
    }

    private static ClientAttendees[] GenerateQRCodes(AttendeeDto[] contestants)
    {
        QRCodeGenerator qRCodeGenerator = new();

        List<ClientAttendees> clientContestants = [.. contestants.Select(x => new ClientAttendees()
          {
            Id = x.Id,
            Name = x.Name,
            User = x.User,
            TableRow = x.TableRow,
            Description = x.Description,
            TableNumber = x.TableNumber,
            IsRegistered = x.IsRegistered,
            RegisteredAtDoor = x.RegisteredAtDoor,
            RegisteredLeaving = x.RegisteredLeaving,
            RegisteredMissing = x.RegisteredMissing,
          })];
        foreach (var item in clientContestants)
        {
            QRCodeData qRCodeData = qRCodeGenerator.CreateQrCode((item.IsRegistered && !item.RegisteredLeaving.HasValue ? "Exit/" : "Entry/") + item.Id, QRCodeGenerator.ECCLevel.H);
            PngByteQRCode qRCode = new(qRCodeData);
            item.EntryCode = ImageSource.FromStream(() => new MemoryStream(qRCode.GetGraphic(20)));
        }
        return [.. clientContestants];
    }
}