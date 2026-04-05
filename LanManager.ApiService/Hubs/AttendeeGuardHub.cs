using LanManager.Data.DTOs.Attendees;
using Microsoft.AspNetCore.SignalR;

namespace LanManager.ApiService.Hubs;

public class AttendeeGuardHub : Hub
{
    public async Task RegisterAttendee(string user)
    {
        await Clients.All.SendAsync("AttendeeRegistered", user);
    }

    public async Task AttendeeRegisteredAtDoor(AttendeeDto dto)
    {
        await Clients.User(dto.User?.Id ?? "").SendAsync("AttendeeRegisteredAtDoor", dto);
    }
}
