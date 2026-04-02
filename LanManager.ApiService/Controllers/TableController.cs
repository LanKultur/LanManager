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
public class TableController(LanManagerContext dbContext) : ControllerBase
{
    private readonly LanManagerContext _dbContext = dbContext;

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] TableDto dto, CancellationToken cancellationToken = default)
    {
        TableRow? tableRow = dto.TableRow != null ? await _dbContext.Rows.FirstOrDefaultAsync(x => x.Id == dto.TableRow.Id, cancellationToken: cancellationToken) : null;
        if (tableRow == null) return BadRequest(ModelState);

        Table table = new()
        {
            Number = dto.Number,
            TableRow = tableRow
        };
        await _dbContext.AddAsync(table, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreatedResult("", table.Id);
    }
}
