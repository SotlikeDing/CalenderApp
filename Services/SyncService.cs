using CalendarApp.Data;
using CalendarApp.Models;
using Microsoft.EntityFrameworkCore;
using Supabase;

namespace CalendarApp.Services;

public class SyncService
{
    private readonly CalendarDbContext _dbContext;
    private readonly Supabase.Client _supabase;
    private readonly PairingService _pairingService;

    public SyncService(CalendarDbContext dbContext, Supabase.Client supabase, PairingService pairingService)
    {
        _dbContext = dbContext;
        _supabase = supabase;
        _pairingService = pairingService;
    }

    public async Task SyncAsync()
    {
        var syncState = await _pairingService.GetSyncStateAsync();
        if (syncState == null || syncState.LocalSyncKey == null) return;

        Guid syncKey = syncState.LocalSyncKey.Value;

        // 1. Pull changes from Supabase
        await PullChangesAsync(syncKey, syncState.LastSuccessfulSyncAt);

        // 2. Push local changes to Supabase
        await PushChangesAsync(syncKey, syncState.LastSuccessfulSyncAt);

        // 3. Update last sync time
        syncState.LastSuccessfulSyncAt = DateTime.UtcNow;
        _dbContext.SyncStates.Update(syncState);
        await _dbContext.SaveChangesAsync();
    }

    private async Task PullChangesAsync(Guid syncKey, DateTime lastSync)
    {
        var remoteResults = await _supabase.From<RemoteCalendarEvent>()
            .Where(x => x.SyncKey == syncKey)
            .Where(x => x.LastModifiedAt > lastSync)
            .Get();

        foreach (var remoteEvent in remoteResults.Models)
        {
            var localEvent = await _dbContext.Events.FindAsync(remoteEvent.Id);
            if (localEvent == null)
            {
                _dbContext.Events.Add(remoteEvent.ToLocal());
            }
            else if (remoteEvent.LastModifiedAt > localEvent.LastModifiedAt)
            {
                // Mapping Remote back to Local
                var updatedLocal = remoteEvent.ToLocal();
                _dbContext.Entry(localEvent).CurrentValues.SetValues(updatedLocal);
            }
        }
        await _dbContext.SaveChangesAsync();
    }

    private async Task PushChangesAsync(Guid syncKey, DateTime lastSync)
    {
        var localChanges = await _dbContext.Events
            .Where(x => x.LastModifiedAt > lastSync)
            .ToListAsync();

        if (localChanges.Any())
        {
            var remoteChanges = localChanges.Select(x => {
                var r = x.ToRemote();
                r.SyncKey = syncKey;
                return r;
            }).ToList();

            await _supabase.From<RemoteCalendarEvent>().Upsert(remoteChanges);
        }
    }
}
