using LanManager.CrewApp.HttpClients;

namespace LanManager.CrewApp.Views;

public partial class MainPage : ContentPage
{
	private LanManagerHttpClient _httpClient;
	public MainPage(LanManagerHttpClient httpClient)
	{
		_httpClient = httpClient;
		InitializeComponent();
		Counter.Text = "0";
	}

	private async void OnGetCurrentContestantsClicked(object? sender, EventArgs e)
	{
		Shell.SetNavBarIsVisible(Content, true);
	}

	private async void OnLogOutClicked(object? sender, EventArgs e)
	{
		_ = SecureStorage.Remove("user");
		_ = SecureStorage.Remove("auth_token");
		await Shell.Current.GoToAsync("///LoginPage");
	}
}
