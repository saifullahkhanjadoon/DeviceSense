namespace DeviceSense.Core.Models.SystemHealth;

public class SystemHealthInfo
{
    public bool WindowsUpdatePending { get; set; }
    public DateTime LastUpdateCheck { get; set; }
    public List<PendingUpdate> PendingUpdates { get; set; } = new();
    public List<CrashLogEntry> RecentCrashes { get; set; } = new();
    public TimeSpan Uptime { get; set; }
    public DateTime LastBootTime { get; set; }
    public List<StartupApp> StartupApps { get; set; } = new();
    public double TotalStartupImpactSeconds { get; set; }
}

public class PendingUpdate
{
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public bool IsCritical { get; set; }
}

public class CrashLogEntry
{
    public DateTime OccurredAt { get; set; }
    public string Source { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string EventId { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
}

public class StartupApp
{
    public string Name { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string ImpactLevel { get; set; } = string.Empty;
    public double ImpactSeconds { get; set; }
    public bool IsEnabled { get; set; }
    public string RegistryKey { get; set; } = string.Empty;
    public int DaysSinceLastUsed { get; set; }
}
