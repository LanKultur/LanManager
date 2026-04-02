using LanManager.Data;
using LanManager.Data.DTOs;
using LanManager.Data.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LanManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Event)]
public class EventController(LanManagerContext dbContext) : ControllerBase
{
    private readonly LanManagerContext _dbContext = dbContext;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventDto>>> GetAll(CancellationToken cancellationToken = default)
    {
        return Ok(_dbContext.Events.SelectDtos().ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] CreateEventDto dto, CancellationToken cancellationToken = default)
    {
        var lanEvent = dto.SelectFromDto();
        await _dbContext.AddAsync(lanEvent, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Created("", lanEvent.Id);
    }
}
