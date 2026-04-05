using LanManager.Data.DTOs.Identity;
using LanManager.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace LanManager.Data.DTOs;

public class TableDto
{
    public Guid Id { get; init; }
    public int Number { get; init; }

    public TableRowDto? TableRow { get; init; }
    public ApplicationUserLimitedDto? User { get; init; }
}

public static class TableDtoExtensions
{
    public static TableDto? SelectDto(this Table? table)
    {
        return table != null ? new()
        {
            Id = table.Id,
            Number = table.Number,
            User = table.User.SelectLimitedDto(),
            TableRow = table.TableRow.SelectDto()
        } : null;
    }

    public static IQueryable<TableDto> SelectDtos(this IQueryable<Table> query)
    {
        return query.Select(table => new TableDto()
        {
            Id = table.Id,
            Number = table.Number,
            User = table.User.SelectLimitedDto()
        });
    }

    public static ICollection<TableDto> SelectDtos(this ICollection<Table> query)
    {
        return [.. query.Select(table => new TableDto()
        {
            Id = table.Id,
            Number = table.Number,
            User = table.User.SelectLimitedDto()
        })];
    }
}