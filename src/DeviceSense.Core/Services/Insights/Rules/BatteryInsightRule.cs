using DeviceSense.Core.Models;

namespace DeviceSense.Core.Services.Insights.Rules;

public class BatteryInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var bat = snapshot.Battery;
        if (bat == null) return null;
        var severity = bat.HealthPercent switch
        {
            >= 80 => InsightSeverity.Good,
            >= 60 => InsightSeverity.Warning,
            _ => InsightSeverity.Critical
        };
        var msg = severity == InsightSeverity.Good
            ? $"Battery health is excellent at {bat.HealthPercent}%. Keep using the original charger."
            : severity == InsightSeverity.Warning
                ? $"Battery health is at {bat.HealthPercent}%. {bat.EstimatedReplacementNote}."
                : $"Battery health is critically low at {bat.HealthPercent}%. Plan replacement soon.";
        return new Insight
        {
            Category = "Battery", Title = "Battery Insight", Severity = severity,
            Message = msg, SuggestedAction = "Battery Details", ActionLabel = "Battery Details"
        };
    }
}

public class StartupInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var sh = snapshot.SystemHealth;
        if (sh == null) return null;
        var slowApps = sh.StartupApps.Where(a => a.IsEnabled && a.DaysSinceLastUsed > 30).ToList();
        var totalImpact = sh.StartupApps.Where(a => a.IsEnabled).Sum(a => a.ImpactSeconds);
        var severity = totalImpact > 15 ? InsightSeverity.Warning : totalImpact > 8 ? InsightSeverity.Warning : InsightSeverity.Good;
        var msg = slowApps.Any()
            ? $"{slowApps.Count} apps add {totalImpact:F0}s to boot and haven't been opened in 30 days — disable them."
            : $"Startup apps add {totalImpact:F0}s to boot time. Consider reviewing startup programs.";
        return new Insight
        {
            Category = "Startup", Title = "Startup Insight", Severity = severity,
            Message = msg, SuggestedAction = "Manage Startup", ActionLabel = "Manage Startup"
        };
    }
}

public class StorageInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var storage = snapshot.Storage;
        if (storage == null) return null;
        var freePercent = storage.TotalGB > 0 ? (storage.FreeGB / storage.TotalGB) * 100 : 50;
        var severity = freePercent < 10 ? InsightSeverity.Critical : freePercent < 20 ? InsightSeverity.Warning : InsightSeverity.Good;
        var msg = severity == InsightSeverity.Good
            ? $"Storage is healthy with {storage.FreeGB:F0} GB free."
            : $"Downloads folder is using {storage.JunkFilesGB:F1} GB. Clean up to free space.";
        return new Insight
        {
            Category = "Storage", Title = "Storage Insight", Severity = severity,
            Message = msg, SuggestedAction = "Clean Now", ActionLabel = "Clean Now"
        };
    }
}

public class NetworkInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var net = snapshot.Network;
        if (net == null) return null;
        var topApp = net.AppUsages.OrderByDescending(a => a.TotalMB).FirstOrDefault();
        var severity = (topApp?.TotalMB ?? 0) > 1024 ? InsightSeverity.Warning : InsightSeverity.Good;
        var msg = topApp != null && topApp.TotalMB > 500
            ? $"{topApp.AppName} used {topApp.TotalMB / 1024.0:F1} GB today — review background sync settings."
            : "Network usage is within normal range.";
        return new Insight
        {
            Category = "Network", Title = "Network Insight", Severity = severity,
            Message = msg, SuggestedAction = "View Details", ActionLabel = "View Details"
        };
    }
}

public class SecurityInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var sec = snapshot.Security;
        if (sec == null) return null;
        var severity = !sec.DefenderEnabled || !sec.FirewallEnabled ? InsightSeverity.Critical
            : sec.OutdatedDriverCount > 0 ? InsightSeverity.Warning : InsightSeverity.Good;
        var msg = severity == InsightSeverity.Good
            ? "System is protected. Defender and Firewall are active."
            : sec.OutdatedDriverCount > 0
                ? $"{sec.OutdatedDriverCount} drivers haven't updated in over a year — check for updates."
                : "Windows Defender or Firewall is disabled. Enable protection now.";
        return new Insight
        {
            Category = "Security", Title = "Security Insight", Severity = severity,
            Message = msg, SuggestedAction = "Check Security", ActionLabel = "Check Security"
        };
    }
}

public class DiskHealthInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var storage = snapshot.Storage;
        if (storage == null) return null;
        var unhealthy = storage.Drives.Any(d => !d.SmartHealthy);
        var severity = unhealthy ? InsightSeverity.Critical : InsightSeverity.Good;
        var msg = unhealthy
            ? "Drive shows early warning signs — back up important files immediately."
            : "All drives are healthy. No S.M.A.R.T. warnings detected.";
        return new Insight
        {
            Category = "DiskHealth", Title = "Disk Health Insight", Severity = severity,
            Message = msg, SuggestedAction = "View Details", ActionLabel = "View Details"
        };
    }
}

public class RamInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var ram = snapshot.Ram;
        if (ram == null) return null;
        var severity = ram.UsagePercent > 90 ? InsightSeverity.Critical
            : ram.UsagePercent > 70 ? InsightSeverity.Warning : InsightSeverity.Good;
        var msg = severity == InsightSeverity.Good
            ? $"RAM usage is normal at {ram.UsagePercent:F0}%."
            : $"RAM usage is high ({ram.UsagePercent:F0}%). Close some heavy apps to improve performance.";
        return new Insight
        {
            Category = "RAM", Title = "RAM Insight", Severity = severity,
            Message = msg, SuggestedAction = "Manage Apps", ActionLabel = "Manage Apps"
        };
    }
}

public class CpuInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var cpu = snapshot.Cpu;
        if (cpu == null) return null;
        var severity = cpu.UsagePercent > 90 ? InsightSeverity.Critical
            : cpu.UsagePercent > 75 ? InsightSeverity.Warning : InsightSeverity.Good;
        var msg = severity == InsightSeverity.Good
            ? "CPU usage is in the good range. No heavy load detected."
            : $"CPU usage is high at {cpu.UsagePercent:F0}%. Check for background processes.";
        return new Insight
        {
            Category = "CPU", Title = "Performance Insight", Severity = severity,
            Message = msg, SuggestedAction = "View Processes", ActionLabel = "View Processes"
        };
    }
}

public class PeripheralInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var p = snapshot.Peripherals;
        if (p == null) return null;
        var problemCount = p.Devices.Count(d => !string.Equals(d.Status, "OK", StringComparison.OrdinalIgnoreCase));
        var severity = problemCount > 0 ? InsightSeverity.Warning : InsightSeverity.Good;
        var msg = problemCount > 0
            ? $"{problemCount} connected device(s) report a non-OK status. Reconnect or update their drivers."
            : $"{p.Devices.Count} peripherals detected and reporting normally.";
        return new Insight
        {
            Category = "Peripherals", Title = "Peripheral Insight", Severity = severity,
            Message = msg, SuggestedAction = "Review Devices", ActionLabel = "Review Devices"
        };
    }
}

public class SoftwareInsightRule : IInsightRule
{
    public Insight? Evaluate(SystemSnapshot snapshot)
    {
        var software = snapshot.Software;
        if (software == null) return null;
        var staleCount = software.InstalledApps.Count(a => a.IsOutdated);
        var severity = staleCount > 0 ? InsightSeverity.Warning : InsightSeverity.Good;
        var msg = staleCount > 0
            ? $"{staleCount} installed apps look stale. Review apps you no longer use and update important software."
            : $"{software.TotalApps} installed apps inventoried. No stale apps detected by the local rules.";
        return new Insight
        {
            Category = "Software", Title = "Software Insight", Severity = severity,
            Message = msg, SuggestedAction = "Review Software", ActionLabel = "Review Software"
        };
    }
}
