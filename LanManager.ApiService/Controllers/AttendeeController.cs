using LanManager.Data;
using LanManager.Data.DTOs.Attendees;
using LanManager.Data.Models;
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
    public async Task<ActionResult<IEnumerable<AttendeeDto>>> GetAll(CancellationToken cancellationToken = default)
    {
        AttendeeDto[] attendees = await _dbContext.Attendees
            .Where(x => x.UserId == User.UserId())
            .SelectDtos().ToArrayAsync();
        return new OkObjectResult(attendees);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IEnumerable<AttendeeDto>>> Get(string id, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(id, out Guid guid)) return BadRequest();
        AttendeeDto? attendee = await _dbContext.Attendees
            .Where(x => x.UserId == User.UserId() && x.Id == guid)
            .SelectDtos().FirstOrDefaultAsync(cancellationToken);
        return attendee != null ? new OkObjectResult(attendee) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Guid?>> PostNewContestant([FromBody] CreateAttendeeDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        Attendee attendee = new() { Description = dto.Description, Name = dto.Name, IsRegistered = false, UserId = User.UserId() };
        _dbContext.Add(attendee);
        await _dbContext.SaveChangesAsync();
        return new CreatedResult("", attendee.Id);
    }
}
