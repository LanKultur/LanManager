using LanManager.CrewApp.HttpClients;
using LanManager.Data.DTOs;
using System.Text.Json;

namespace LanManager.CrewApp.Views;

public partial class LoginPage : ContentPage
{
    private AuthClient _httpClient;

    public LoginPage(AuthClient httpClient)
	{
        _httpClient = httpClient;
        InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await AnimateText();
    }

    private async Task AnimateText()
    {
        while (true)
        {
            adminTxt.Opacity = 0.2;
            await adminTxt.FadeToAsync(1, 2000);
            await adminTxt.FadeToAsync(0.2, 2000);
        }
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        var login = new LoginDto()
        {
            RoleScope = "Admin",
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