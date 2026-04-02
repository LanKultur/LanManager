using LanManager.Crew.HttpClients;

namespace LanManager.Crew.Views;

public partial class MainPage : ContentPage
{
	private GameVilleContestantHttpClient _httpClient;
	public MainPage(GameVilleContestantHttpClient httpClient)
	{
		_httpClient = httpClient;
		InitializeComponent();
		Counter.Text = "0";
	}

	private async void OnGetCurrentContestantsClicked(object? sender, EventArgs e)
	{
		Shell.SetNavBarIsVisible(Content, true);
		var response = await _httpClient.GetContestantsAsync();
		Counter.Text = (response?.Length ?? 0).ToString();
	}

	private async void OnLogOutClicked(object? sender, EventArgs e)
	{
		_ = SecureStorage.Remove("user");
		_ = SecureStorage.Remove("auth_token");
		await Shell.Current.GoToAsync("///LoginPage");
	}
}
