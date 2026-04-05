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
[Authorize(Roles = Roles.ScanInScope)]
public class ExitController(LanManagerContext dbContext, IHubContext<AttendeeGuardHub> attendeeGuardHub) : ControllerBase
{
    private readonly LanManagerContext _dbContext = dbContext;
    private readonly IHubContext<AttendeeGuardHub> _attendeeGuardHub = attendeeGuardHub;

    [HttpPatch("{id}")]
    public async Task<ActionResult> PatchAttendeeLeaving(Guid id, CancellationToken cancellationToken = default)
    {
        var attendee = await _dbContext.Attendees.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (attendee == null) return NotFound();

        attendee.RegisteredLeaving = DateTime.UtcNow;

        await _dbContext.DoorLogs.AddAsync(new DoorLog()
        {
            Attendee = attendee,
            IsEntry = false,
            Timestamp = attendee.RegisteredLeaving.Value
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        Attendee[] array = [attendee];
        AttendeeDto dto = array.AsQueryable().SelectDtos().First();

        await _attendeeGuardHub.Clients.User(dto.User?.Id ?? "").SendAsync("AttendeeRegisteredAtDoor", dto);

        return NoContent();
    }
}
