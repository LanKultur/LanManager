using LanManager.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LanManager.Data;

public class LanManagerContext(DbContextOptions<LanManagerContext> options) : IdentityDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }

    public virtual DbSet<Attendee> Attendees { get; set; }
    public virtual DbSet<Table> Tables { get; set; }
    public virtual DbSet<TableRow> Rows { get; set; }
    public virtual DbSet<Event> Events { get; set; }
    public virtual DbSet<DoorLog> DoorLogs { get; set; }
}
