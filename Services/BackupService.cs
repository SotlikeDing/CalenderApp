using System.Text.Json;
using CalendarApp.Data;
using CalendarApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendarApp.Services;

public class BackupService
{
    private readonly CalendarDbContext _dbContext;

    public BackupService(CalendarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> ExportDataAsync()
    {
        var events = await _dbContext.Events.ToListAsync();
        var categories = await _dbContext.Categories.ToListAsync();

        var data = new
        {
            Events = events,
            Categories = categories,
            ExportDate = DateTime.UtcNow
        };

        return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
    }

    public async Task ImportDataAsync(string json)
    {
        var data = JsonSerializer.Deserialize<BackupData>(json);
        if (data == null) return;

        if (data.Categories != null)
        {
            foreach (var category in data.Categories)
            {
                if (!await _dbContext.Categories.AnyAsync(c => c.Id == category.Id))
                {
                    _dbContext.Categories.Add(category);
                }
            }
        }

        if (data.Events != null)
        {
            foreach (var @event in data.Events)
            {
                if (!await _dbContext.Events.AnyAsync(e => e.Id == @event.Id))
                {
                    _dbContext.Events.Add(@event);
                }
            }
        }

        await _dbContext.SaveChangesAsync();
    }

    private class BackupData
    {
        public List<CalendarEvent>? Events { get; set; }
        public List<Category>? Categories { get; set; }
    }
}
