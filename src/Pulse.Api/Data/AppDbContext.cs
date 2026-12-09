using Microsoft.EntityFrameworkCore;
using Pulse.Api.Monitors;

namespace Pulse.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SiteMonitor> Monitors => Set<SiteMonitor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Статус строкой: читается в psql и не ломается, если переставить значения enum
        modelBuilder.Entity<SiteMonitor>()
            .Property(m => m.LastStatus)
            .HasConversion<string>();
    }
}
