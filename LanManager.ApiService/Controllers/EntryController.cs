using LanManager.ApiService.Hubs;
using LanManager.Data;
using LanManager.Data.DTOs.Attendees;
using LanManager.Data.Models;
using LanManager.Data.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace LanManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles=Roles.ScanInScope)]
public class EntryController(LanManagerContext dbContext, IHubContext<AttendeeGuardHub> attendeeGuardHub) : ControllerBase
{
    private readonly LanManagerContext _dbContext = dbContext;
    private readonly IHubContext<AttendeeGuardHub> _attendeeGuardHub = attendeeGuardHub;

    [HttpPatch("{id}")]
    public async Task<ActionResult> PatchAttendeeEntering(Guid id, CancellationToken cancellationToken = default)
    {
        var attendee = await _dbContext.Attendees.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);
        if (attendee == null) return NotFound();

        attendee.IsRegistered = true;
        attendee.RegisteredAtDoor ??= DateTime.UtcNow;
        attendee.RegisteredLeaving = null;

        await _dbContext.DoorLogs.AddAsync(new DoorLog()
        {
            Attendee = attendee,
            IsEntry = true,
            Timestamp = DateTime.UtcNow
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        Attendee[] array = [attendee];
        AttendeeDto dto = array.AsQueryable().SelectDtos().First();
        var c = _attendeeGuardHub.Clients.All;
        await _attendeeGuardHub.Clients.User(dto.User?.Id ?? "").SendAsync("AttendeeRegisteredAtDoor", dto);

        return NoContent();
    }
}
