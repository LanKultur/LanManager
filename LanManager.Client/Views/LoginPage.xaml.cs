using LanManager.Client.HttpClients;
using LanManager.Data.DTOs;
using System.Text.Json;

namespace LanManager.Client.Views;

public partial class LoginPage : ContentPage
{
    private AuthClient _httpClient;

    public LoginPage(AuthClient httpClient)
	{
        _httpClient = httpClient;
        InitializeComponent();
	}

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        var login = new LoginDto()
        {
            RoleScope = "Client",
            Email = UserName.Text,
            Password = Password.Text
        };
        var response = await _httpClient.LogInAsync(login);

        if (response != null)
        {
            await SecureStorage.SetAsync("user", JsonSerializer.Serialize(login));
            await SecureStorage.SetAsync("auth_token", response.Jwt);

            await Shell.Current.GoToAsync("///MainPage");
        }
    }
}