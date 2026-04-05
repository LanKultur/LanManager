using LanManager.Data;
using LanManager.Data.DTOs.Attendees;
using LanManager.Data.Extensions;
using LanManager.Data.Models;
using LanManager.Data.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LanManager.ApiService.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AttendeeController(LanManagerContext dbContext) : ControllerBase
{
    private readonly LanManagerContext _dbContext = dbContext;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AttendeeDto>>> GetAll(string? eventId = null, CancellationToken cancellationToken = default)
    {
        if (eventId == null || !Guid.TryParse(eventId, out Guid eventGuid)) return BadRequest();

        AttendeeDto[] attendees = await _dbContext.Attendees
            .WhereIf(!User.IsInRole(Roles.Admin), x => x.UserId == User.UserId())
            .Where(x => x.Event != null && x.Event.Id == eventGuid)
            .SelectDtos().ToArrayAsync(cancellationToken);
        return Ok(attendees);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IEnumerable<AttendeeDto>>> Get(string id, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(id, out Guid guid)) return BadRequest();
        AttendeeDto? attendee = await _dbContext.Attendees
            .Where(x => x.UserId == User.UserId() && x.Id == guid)
            .SelectDtos().FirstOrDefaultAsync(cancellationToken);
        return attendee != null ? Ok(attendee) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Guid?>> PostNewContestant([FromBody] CreateAttendeeDto dto, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(dto.EventId, out Guid eventId)) return BadRequest();

        Event? lanEvent = await _dbContext.Events.FirstOrDefaultAsync(x => x.Id == eventId, cancellationToken);
        if (lanEvent == null) return NotFound("Event not found");

        Attendee attendee = new()
        {
            Name = dto.Name,
            Event = lanEvent,
            IsRegistered = false,
            UserId = User.UserId(),
            Description = dto.Description
        };
        await _dbContext.AddAsync(attendee, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Created("", attendee.Id);
    }
}
