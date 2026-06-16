using CalendarApp.Data;
using CalendarApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendarApp.Services;

public class PairingService
{
    private readonly CalendarDbContext _dbContext;

    public PairingService(CalendarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SyncState?> GetSyncStateAsync()
    {
        return await _dbContext.SyncStates.FirstOrDefaultAsync();
    }

    public async Task<SyncState> InitializeSyncStateAsync()
    {
        var existing = await GetSyncStateAsync();
        if (existing != null) return existing;

        var newState = new SyncState
        {
            LocalSyncKey = Guid.NewGuid(),
            SecretPhrase = GenerateSecretPhrase(6)
        };

        _dbContext.SyncStates.Add(newState);
        await _dbContext.SaveChangesAsync();

        return newState;
    }

    public async Task LinkDeviceAsync(Guid syncKey, string secretPhrase)
    {
        var existing = await GetSyncStateAsync();
        if (existing != null)
        {
            existing.LocalSyncKey = syncKey;
            existing.SecretPhrase = secretPhrase;
            _dbContext.SyncStates.Update(existing);
        }
        else
        {
            _dbContext.SyncStates.Add(new SyncState
            {
                LocalSyncKey = syncKey,
                SecretPhrase = secretPhrase
            });
        }
        await _dbContext.SaveChangesAsync();
    }

    private string GenerateSecretPhrase(int length)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // Removed ambiguous characters
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
