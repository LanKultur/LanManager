using LanManager.Data.DTOs;
using LanManager.Data.DTOs.Identity;
using System.Net.Http.Json;
using System.Text.Json;

namespace LanManager.CrewApp.HttpClients;

public class AuthClient
{
    private readonly HttpClient _httpClient;

    public AuthClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApplicationUserDto?> LogInAsync(LoginDto? login, CancellationToken cancellationToken = default)
    {
        if (login == null)
        {
            string? loginInfo = await SecureStorage.GetAsync("user");
            login = !string.IsNullOrEmpty(loginInfo) ?
                JsonSerializer.Deserialize<LoginDto>(loginInfo) :
                throw new ArgumentNullException(nameof(loginInfo));
        }
        var response = await _httpClient.PostAsJsonAsync("/Identity/Account/Login", login, cancellationToken);
        var content = await response.Content.ReadAsStringAsync();
        return response.IsSuccessStatusCode ? JsonSerializer.Deserialize<ApplicationUserDto>(await response.Content.ReadAsStringAsync(cancellationToken)) : null;
    }
}
