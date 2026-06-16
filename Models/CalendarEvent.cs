using System.ComponentModel.DataAnnotations;
using Postgrest.Attributes;
using Postgrest.Models;

namespace CalendarApp.Models;

// --- LOCAL SQLITE MODELS (Used by EF Core) ---

[Microsoft.EntityFrameworkCore.Index(nameof(SyncKey))]
public class CalendarEvent
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SyncKey { get; set; }
    [Required]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public DateTime StartTimeLocal { get; set; }
    public DateTime EndTimeLocal { get; set; }
    public bool IsAllDay { get; set; }
    public string? RecurrenceRule { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;

    // Helper to convert to Remote format
    public RemoteCalendarEvent ToRemote() => new()
    {
        Id = Id, SyncKey = SyncKey, Title = Title, Description = Description,
        CategoryId = CategoryId, StartTimeLocal = StartTimeLocal,
        EndTimeLocal = EndTimeLocal, IsAllDay = IsAllDay,
        RecurrenceRule = RecurrenceRule, IsDeleted = IsDeleted,
        LastModifiedAt = LastModifiedAt
    };
}

[Microsoft.EntityFrameworkCore.Index(nameof(SyncKey))]
public class Category
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SyncKey { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#bb86fc";
    public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
}

public class SyncState
{
    [Key]
    public int Id { get; set; }
    public DateTime LastSuccessfulSyncAt { get; set; }
    public Guid? LocalSyncKey { get; set; }
    public string? SecretPhrase { get; set; }
}

// --- REMOTE SUPABASE MODELS (Used by Supabase Client) ---

[Postgrest.Attributes.Table("events")]
public class RemoteCalendarEvent : BaseModel
{
    [Postgrest.Attributes.PrimaryKey("id")]
    public Guid Id { get; set; }
    
    [Postgrest.Attributes.Column("sync_key")]
    public Guid SyncKey { get; set; }
    
    [Postgrest.Attributes.Column("title")]
    public string Title { get; set; } = string.Empty;
    
    [Postgrest.Attributes.Column("description")]
    public string? Description { get; set; }
    
    [Postgrest.Attributes.Column("category_id")]
    public Guid CategoryId { get; set; }
    
    [Postgrest.Attributes.Column("start_time_local")]
    public DateTime StartTimeLocal { get; set; }
    
    [Postgrest.Attributes.Column("end_time_local")]
    public DateTime EndTimeLocal { get; set; }
    
    [Postgrest.Attributes.Column("is_all_day")]
    public bool IsAllDay { get; set; }
    
    [Postgrest.Attributes.Column("recurrence_rule")]
    public string? RecurrenceRule { get; set; }
    
    [Postgrest.Attributes.Column("is_deleted")]
    public bool IsDeleted { get; set; }
    
    [Postgrest.Attributes.Column("last_modified_at")]
    public DateTime LastModifiedAt { get; set; }

    // Helper to convert back to Local format
    public CalendarEvent ToLocal() => new()
    {
        Id = Id, SyncKey = SyncKey, Title = Title, Description = Description,
        CategoryId = CategoryId, StartTimeLocal = StartTimeLocal,
        EndTimeLocal = EndTimeLocal, IsAllDay = IsAllDay,
        RecurrenceRule = RecurrenceRule, IsDeleted = IsDeleted,
        LastModifiedAt = LastModifiedAt
    };
}
