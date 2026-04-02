using LanManager.Data.DTOs.Attendees;
using LanManager.Data.Enumerators;
using LanManager.Data.Models;

namespace LanManager.Data.DTOs;
public class EventDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required DateTime Start { get; init; }
    public required DateTime End { get; init; }
    public required LanLocation Location { get; init; }

    public List<TableRowDto> TableRows { get; init; } = [];
    public List<Attendee> Attendees { get; init; } = [];
}

public class CreateEventDto
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required DateTime Start { get; init; }
    public required DateTime End { get; init; }
    public required LanLocation Location { get; init; }
}


public static class EventDtoExtensions
{
    public static IQueryable<EventDto> SelectDtos(this IQueryable<Event> query)
    {
        return query.Select(x => new EventDto()
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            Start = x.Start,
            End = x.End,
            Location = x.Location,
            TableRows = x.TableRows.SelectDtos().ToList()
        });
    }

    public static Event SelectFromDto(this CreateEventDto dto)
    {
        return new()
        {
            Description = dto.Description,
            Start = dto.Start,
            End = dto.End,
            Location = dto.Location,
            Name = dto.Name
        };
    }
}