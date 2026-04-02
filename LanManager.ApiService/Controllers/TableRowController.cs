using LanManager.Data;
using LanManager.Data.DTOs;
using LanManager.Data.Models;
using LanManager.Data.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LanManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Admin)]
public class TableRowController(LanManagerContext dbContext) : ControllerBase
{
    private readonly LanManagerContext _dbContext = dbContext;

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] TableRowDto dto, CancellationToken cancellationToken = default)
    {
        Event _event = (dto.Event != null ? await _dbContext.Events.FirstOrDefaultAsync(x => x.Id == dto.Event.Id, cancellationToken) : null) ?? _dbContext.Events.First();
        TableRow tableRow = new() { RowNumber = dto.RowNumber, Event = _event };
        await _dbContext.AddAsync(tableRow, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreatedResult("", tableRow.Id);
    }
}
