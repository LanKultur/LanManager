using LanManager.Data.Models.Identity;

namespace LanManager.Data.Models;
public class Table
{
    public Guid Id { get; init; }
    public int Number { get; init; }

    public virtual required TableRow TableRow { get; init; }
    public virtual ApplicationUser? User { get; init; }
}
