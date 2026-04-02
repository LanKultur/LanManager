using LanManager.Data.Models;

namespace LanManager.Data.DTOs;
public class TableRowDto
{
    public Guid Id { get; init; }
    public int RowNumber { get; init; }
    public EventDto? Event { get; init; }

    public List<TableDto> Tables { get; init; } = [];
}
public static class TableRowDtoExtensions
{
    public static TableRowDto SelectDto(this TableRow tableRow)
    {
        return new() { Id = tableRow.Id, RowNumber = tableRow.RowNumber, Tables = [.. tableRow.Tables.SelectDtos()] };
    }

    public static IQueryable<TableRowDto> SelectDtos(this IQueryable<TableRow> query)
    {
        return query.Select(x => new TableRowDto()
        {
            Id = x.Id,
            RowNumber = x.RowNumber,
            Tables = x.Tables.SelectDtos().ToList()
        });
    }

    public static ICollection<TableRowDto> SelectDtos(this ICollection<TableRow> query)
    {
        return [.. query.Select(x => new TableRowDto()
        {
            Id = x.Id,
            RowNumber = x.RowNumber,
            Tables = [.. x.Tables.SelectDtos()]
        })];
    }
}