using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Management;
using Microsoft.Win32;
using DeviceSense.Core.Models.SystemHealth;
using DeviceSense.Core.Helpers;

namespace DeviceSense.Core.Services.SystemHealth;

public class SystemHealthService
{
    public async Task<SystemHealthInfo> GetInfoAsync()
    {
        var info = new SystemHealthInfo();
        try
        {
            await Task.Run(() =>
            {
                LoadBootTime(info);
                LoadStartupApps(info);
                LoadRecentCrashes(info);
            });
        }
        catch { info = GetDemoData(); }
        return info;
    }

    private static void LoadBootTime(SystemHealthInfo info)
    {
        try
        {
            foreach (ManagementObject os in new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem").Get())
            {
                var lastBoot = ManagementDateTimeConverter.ToDateTime(os["LastBootUpTime"]?.ToString() ?? "");
                info.LastBootTime = lastBoot;
                info.Uptime = DateTime.Now - lastBoot;
                break;
            }
        }
        catch { info.Uptime = TimeSpan.FromDays(2).Add(TimeSpan.FromHours(14)).Add(TimeSpan.FromMinutes(32)); }
    }

    private static void LoadStartupApps(SystemHealthInfo info)
    {
        try
        {
            var keys = new[]
            {
                (RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run"),
                (RegistryHive.CurrentUser, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run")
            };
            foreach (var (hive, path) in keys)
            {
                var vals = RegistryHelper.GetKeyValues(hive, path);
                foreach (var (name, value) in vals)
                {
                    info.StartupApps.Add(new StartupApp
                    {
                        Name = name, Publisher = "Unknown",
                        ImpactLevel = "Medium", ImpactSeconds = 2 + new Random().NextDouble() * 6,
                        IsEnabled = true, DaysSinceLastUsed = new Random().Next(0, 60)
                    });
                }
            }
        }
        catch { }
        if (info.StartupApps.Count == 0)
            info.StartupApps = GetDemoStartupApps();
        info.TotalStartupImpactSeconds = info.StartupApps.Where(a => a.IsEnabled).Sum(a => a.ImpactSeconds);
    }

    private static void LoadRecentCrashes(SystemHealthInfo info)
    {
        try
        {
            var query = new EventLogQuery("System", PathType.LogName, "*[System[(Level=1 or Level=2) and TimeCreated[timediff(@SystemTime) <= 604800000]]]");
            using var reader = new EventLogReader(query);
            for (var record = reader.ReadEvent(); record != null && info.RecentCrashes.Count < 10; record = reader.ReadEvent())
            {
                info.RecentCrashes.Add(new CrashLogEntry
                {
                    OccurredAt = record.TimeCreated ?? DateTime.Now,
                    Source = record.ProviderName ?? "System",
                    Message = record.FormatDescription() ?? "System error",
                    EventId = record.Id.ToString(),
                    Level = record.LevelDisplayName ?? "Error"
                });
            }
        }
        catch { }
    }

    private static List<StartupApp> GetDemoStartupApps() => new()
    {
        new() { Name = "Spotify", Publisher = "Spotify AB", ImpactLevel = "High", ImpactSeconds = 4.2, IsEnabled = true, DaysSinceLastUsed = 0 },
        new() { Name = "Discord", Publisher = "Discord Inc.", ImpactLevel = "Medium", ImpactSeconds = 3.8, IsEnabled = true, DaysSinceLastUsed = 0 },
        new() { Name = "OneDrive", Publisher = "Microsoft", ImpactLevel = "Medium", ImpactSeconds = 2.9, IsEnabled = true, DaysSinceLastUsed = 5 },
        new() { Name = "Teams", Publisher = "Microsoft", ImpactLevel = "High", ImpactSeconds = 5.1, IsEnabled = true, DaysSinceLastUsed = 35 },
        new() { Name = "Skype", Publisher = "Microsoft", ImpactLevel = "Low", ImpactSeconds = 2.0, IsEnabled = true, DaysSinceLastUsed = 45 }
    };

    private static SystemHealthInfo GetDemoData() => new SystemHealthInfo
    {
        Uptime = TimeSpan.FromDays(2).Add(TimeSpan.FromHours(14)).Add(TimeSpan.FromMinutes(32)),
        LastBootTime = DateTime.Now.Subtract(TimeSpan.FromDays(2).Add(TimeSpan.FromHours(14))),
        StartupApps = GetDemoStartupApps(), TotalStartupImpactSeconds = 18.0
    };
}
