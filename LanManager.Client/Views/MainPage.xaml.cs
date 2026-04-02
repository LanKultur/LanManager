using LanManager.Client.HttpClients;
using LanManager.Client.Models;
using LanManager.Data.DTOs.Attendees;
using LanManager.Data.Models;
using QRCoder;

namespace LanManager.Client.Views;

public partial class MainPage : ContentPage
{
    private LanManagerHttpClient _httpClient;

	public ClientContestant[] Contestants = [];

	public bool IsRefreshing = false;

	public MainPage(LanManagerHttpClient httpClient)
	{
		_httpClient = httpClient;
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

		await FetchContestants();
    }

	private async void OnFetchContestantsClicked(object? sender, EventArgs e)
	{
		await FetchContestants();
	}

	private async Task FetchContestants()
	{
        Contestants = GenerateQRCodes([.. await _httpClient.GetContestantsAsync() ?? []]);

		ContestantCollection.ItemsSource = Contestants;
    }

	private static ClientContestant[] GenerateQRCodes(Attendee[] contestants)
	{
		QRCodeGenerator qRCodeGenerator = new();

		List<ClientContestant> clientContestants = [.. contestants.Select(x => new ClientContestant()
		  {
			Description = x.Description,
			IsRegistered = x.IsRegistered,
			Event = x.Event,
			Id = x.Id,
			Name = x.Name,
			RegisteredAtDoor = x.RegisteredAtDoor,
			RegisteredLeaving = x.RegisteredLeaving,
			RegisteredMissing = x.RegisteredMissing,
			Table = x.Table,
			User = x.User,
			UserId = x.UserId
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