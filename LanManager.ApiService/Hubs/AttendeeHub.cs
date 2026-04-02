using Microsoft.AspNetCore.SignalR;

namespace LanManager.ApiService.Hubs;

public class AttendeeGuardHub : Hub
{
    public async Task RegisterAttendee(string user)
    {
        await Clients.All.SendAsync("AttendeeRegistered", user);
    }
}
