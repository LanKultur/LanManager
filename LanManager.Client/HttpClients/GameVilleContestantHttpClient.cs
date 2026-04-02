using LanManager.Data.DTOs;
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

    public async Task<Contestant[]?> GetContestantsAsync(CancellationToken cancellationToken = default)
    {
        Contestant[]? contestants = [];
        try
        {
            contestants = await _httpClient.GetFromJsonAsync<Contestant[]>(
                "/api/contestant",
                cancellationToken);
        } catch(Exception e)
        {
            _logger.LogError("Cannot recieve contestants, Error: {0}", e.Message);
        }
        return contestants;
    }
}
