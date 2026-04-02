namespace LanManager.Data.Models;
public class TableRow
{
    public Guid Id { get; init; }
    public int RowNumber { get; init; }

    public virtual ICollection<Table> Tables { get; init; } = [];
    public virtual required Event Event { get; init; }
}
