using LanManager.Data;
using LanManager.Data.Models;
using LanManager.Data.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LanManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.ScanInScope)]
public class ExitController(LanManagerContext dbContext) : ControllerBase
{
    private readonly LanManagerContext _dbContext = dbContext;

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

        return NoContent();
    }
}
