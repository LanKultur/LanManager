using LanManager.Data;
using LanManager.Data.Models;
using LanManager.Data.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LanManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles=Roles.ScanInScope)]
public class EntryController(LanManagerContext dbContext) : ControllerBase
{
    private readonly LanManagerContext _dbContext = dbContext;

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

        return NoContent();
    }
}
