using LanManager.Data.DTOs.Identity;
using LanManager.Data.Models;

namespace LanManager.Data.DTOs.Attendees;

public class AttendeeDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required bool IsRegistered { get; set; }

    public IdentityUserLimitedDto? User { get; set; }
    public TableDto? Table { get; set; }
}

public class CreateAttendeeDto
{
    public required string Name { get; init; }
    public required string Description { get; init; }

}

public static class ContestantDtoExtensions
{
    public static IQueryable<AttendeeDto> SelectDtos(this IQueryable<Attendee> query)
    {
        return query.Select(x => new AttendeeDto()
        {
            Id = x.Id,
            Name = x.Name,
            User = x.User.SelectLimitedDto(),
            Table = x.Table.SelectDto(),
            Description = x.Description,
            IsRegistered = x.IsRegistered
        });
    }
}
