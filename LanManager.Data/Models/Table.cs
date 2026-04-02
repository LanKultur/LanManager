using Microsoft.AspNetCore.Identity;

namespace LanManager.Data.Models;
public class Table
{
    public Guid Id { get; init; }
    public int Number { get; init; }

    public virtual required TableRow TableRow { get; init; }
    public virtual IdentityUser? User { get; init; }
}
