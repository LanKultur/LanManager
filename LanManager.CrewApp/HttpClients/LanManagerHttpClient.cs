using LanManager.Data.DTOs.Attendees;
using System.Net.Http.Json;

namespace LanManager.CrewApp.HttpClients;

public class LanManagerHttpClient
{
    private readonly HttpClient _httpClient;

    public LanManagerHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AttendeeDto[]?> GetAttendeesAsync(string eventId, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<AttendeeDto[]>(
            "/api/attendee?eventId=" + eventId,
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
