using CalendarApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendarApp.Data;

public class CalendarDbContext : DbContext
{
    public DbSet<CalendarEvent> Events => Set<CalendarEvent>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<SyncState> SyncStates => Set<SyncState>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "calendar.db3");
        optionsBuilder.UseSqlite($"Filename={dbPath}");
    }
}
