using Microsoft.EntityFrameworkCore;

namespace DeviceSense.Data.Repositories;

public class HealthHistoryRepository
{
    public async Task SaveSnapshotAsync(HealthSnapshot snapshot)
    {
        try
        {
            await using var db = new AppDbContext();
            await db.Database.EnsureCreatedAsync();
            db.HealthSnapshots.Add(snapshot);
            await db.SaveChangesAsync();
        }
        catch { }
    }

    public async Task<List<HealthSnapshot>> GetHistoryAsync(int days = 30)
    {
        try
        {
            await using var db = new AppDbContext();
            await db.Database.EnsureCreatedAsync();
            var since = DateTime.Now.AddDays(-days);
            return await db.HealthSnapshots
                .Where(s => s.CapturedAt >= since)
                .OrderBy(s => s.CapturedAt)
                .ToListAsync();
        }
        catch { return new List<HealthSnapshot>(); }
    }
}
