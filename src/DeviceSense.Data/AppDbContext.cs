using Microsoft.EntityFrameworkCore;

namespace DeviceSense.Data;

public class HealthSnapshot
{
    public int Id { get; set; }
    public DateTime CapturedAt { get; set; }
    public double CpuUsagePercent { get; set; }
    public double RamUsagePercent { get; set; }
    public double StorageUsedGB { get; set; }
    public double BatteryHealthPercent { get; set; }
    public double OverallHealthScore { get; set; }
}

public class AppDbContext : DbContext
{
    public DbSet<HealthSnapshot> HealthSnapshots { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DeviceSense", "history.db");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
        options.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HealthSnapshot>().HasKey(e => e.Id);
    }
}
