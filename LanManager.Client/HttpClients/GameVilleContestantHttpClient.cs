using LanManager.Client.Models;
using LanManager.Data.DTOs;
using LanManager.Data.DTOs.Attendees;
using LanManager.Data.Models;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;

namespace LanManager.Client.HttpClients;

public class LanManagerHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<LanManagerHttpClient> _logger;

    public LanManagerHttpClient(HttpClient httpClient, ILogger<LanManagerHttpClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Uri? BaseAddress => _httpClient.BaseAddress;

    public async Task<AttendeeDto[]?> GetAttendeesAsync(string eventId, CancellationToken cancellationToken = default)
    {
        return await FetchListAsync<AttendeeDto>("/api/attendee?eventId=" + eventId, cancellationToken);
    }

    public async Task<ClientEventDto[]?> GetEvents(CancellationToken cancellationToken = default)
    {
        var events = await FetchListAsync<EventDto>("/api/event", cancellationToken);
        return [.. events.Select(x => new ClientEventDto()
        {
            Id = x.Id,
            Description = x.Description,
            End = x.End,
            Location = x.Location,
            Name = x.Name,
            ImageBase64 = x.ImageBase64,
            Attendees = x.Attendees,
            Start = x.Start,
            TableRows = x.TableRows
        })];

    }

    private async Task<T[]> FetchListAsync<T>(string path, CancellationToken cancellationToken) where T : class
    {
        T[]? res = [];
        try
        {
            res = await _httpClient.GetFromJsonAsync<T[]>(
                path,
                cancellationToken);
        }
        catch (Exception e)
        {
            _logger.LogError("Cannot recieve contestants, Error: {0}", e.Message);
        }

        return res ?? [];
    }
}
