using LanManager.Data.DTOs.Identity;
using LanManager.Data.Models;

namespace LanManager.Data.DTOs.Attendees;

public class AttendeeDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required bool IsRegistered { get; set; }
    public DateTime? RegisteredAtDoor { get; set; }
    public DateTime? RegisteredMissing { get; set; }
    public DateTime? RegisteredLeaving { get; set; }

    public int TableRow { get; init; }
    public int TableNumber { get; init; }

    public ApplicationUserLimitedDto? User { get; set; }
}

public class CreateAttendeeDto
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string EventId { get; init; }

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
            TableRow = x.Table != null ? x.Table.TableRow.RowNumber : 0,
            TableNumber = x.Table != null ? x.Table.Number : 0,
            Description = x.Description,
            IsRegistered = x.IsRegistered,
            RegisteredAtDoor = x.RegisteredAtDoor,
            RegisteredLeaving = x.RegisteredLeaving,
            RegisteredMissing = x.RegisteredMissing,
        });
    }
}
