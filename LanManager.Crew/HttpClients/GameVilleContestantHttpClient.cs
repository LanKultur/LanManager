using LanManager.Data.DTOs.Attendees;
using System.Net.Http.Json;

namespace LanManager.Crew.HttpClients;

public class GameVilleContestantHttpClient
{
    private readonly HttpClient _httpClient;

    public GameVilleContestantHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AttendeeDto[]?> GetContestantsAsync(CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<AttendeeDto[]>(
            "/api/contestant",
            cancellationToken);
    }

    public async Task RegisterAttendeeAtDoor(string id, CancellationToken cancellationToken = default)
    {
        var result = await _httpClient.PatchAsJsonAsync(
            "/api/entry/" + id, new { }, cancellationToken);
    }

    public async Task RegisterAttendeeExit(string id, CancellationToken cancellationToken = default)
    {
        var result = await _httpClient.PatchAsJsonAsync(
            "/api/exit/" + id, new { }, cancellationToken);
    }
}
