using LanManager.Data.Models.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace LanManager.Data.Models;

public class Attendee
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required bool IsRegistered { get; set; }
    public DateTime? RegisteredAtDoor { get; set; }
    public DateTime? RegisteredMissing { get; set; }
    public DateTime? RegisteredLeaving { get; set; }

    #region Foreign Keys
    [ForeignKey("User")]
    public string? UserId { get; set; }
    #endregion

    #region Foreign Key navigations
    public virtual ApplicationUser? User { get; set; }
    public virtual Table? Table { get; set; }
    public virtual Event? Event { get; set; }
    #endregion
}
