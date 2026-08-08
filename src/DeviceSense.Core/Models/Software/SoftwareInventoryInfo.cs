namespace DeviceSense.Core.Models.Software;

public class SoftwareInventoryInfo
{
    public List<InstalledApp> InstalledApps { get; set; } = new();
    public List<InstalledApp> LargestApps => InstalledApps.OrderByDescending(a => a.SizeMB).Take(8).ToList();
    public List<InstalledApp> RecentlyInstalled => InstalledApps.OrderByDescending(a => a.InstallDate).Take(8).ToList();
    public int TotalApps => InstalledApps.Count;
    public double TotalSizeGB => Math.Round(InstalledApps.Sum(a => a.SizeMB) / 1024.0, 1);
}

public class InstalledApp
{
    public string Name { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public DateTime InstallDate { get; set; }
    public double SizeMB { get; set; }
    public string Source { get; set; } = string.Empty;
    public bool IsOutdated { get; set; }
}
