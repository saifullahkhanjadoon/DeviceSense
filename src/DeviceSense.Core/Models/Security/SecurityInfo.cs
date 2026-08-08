namespace DeviceSense.Core.Models.Security;

public class SecurityInfo
{
    public bool DefenderEnabled { get; set; }
    public bool DefenderRealTimeProtection { get; set; }
    public DateTime LastDefenderScan { get; set; }
    public bool FirewallEnabled { get; set; }
    public bool WindowsUpdateEnabled { get; set; }
    public List<DriverInfo> Drivers { get; set; } = new();
    public List<SoftwareInfo> OutdatedSoftware { get; set; } = new();
    public List<PrivacyAccessLog> PrivacyLogs { get; set; } = new();
    public int OutdatedDriverCount { get; set; }
    public bool UacEnabled { get; set; }
}

public class DriverInfo
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public DateTime InstallDate { get; set; }
    public string Manufacturer { get; set; } = string.Empty;
    public bool IsOutdated { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class SoftwareInfo
{
    public string Name { get; set; } = string.Empty;
    public string InstalledVersion { get; set; } = string.Empty;
    public string LatestVersion { get; set; } = string.Empty;
    public bool IsOutdated { get; set; }
}

public class PrivacyAccessLog
{
    public string AppName { get; set; } = string.Empty;
    public string Resource { get; set; } = string.Empty;
    public DateTime AccessTime { get; set; }
}
