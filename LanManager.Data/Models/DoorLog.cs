namespace LanManager.Data.Models;

public class DoorLog
{
    public Guid Id { get; set; }
    public bool IsEntry { get; init; }
    public DateTime Timestamp { get; init; }
    public virtual required Attendee Attendee { get; set; }
}
