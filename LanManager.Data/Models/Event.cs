using LanManager.Data.Enumerators;

namespace LanManager.Data.Models;

public class Event
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required DateTime Start { get; init; } 
    public required DateTime End { get; init; }
    public required LanLocation Location { get; init; }

    #region Foreign Keys
    public virtual ICollection<TableRow> TableRows { get; init; } = [];
    public virtual ICollection<Attendee> Attendees { get; init; } = [];
    #endregion
}
