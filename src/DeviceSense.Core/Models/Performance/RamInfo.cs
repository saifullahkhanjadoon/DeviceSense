namespace DeviceSense.Core.Models.Performance;

public class RamInfo
{
    public double TotalGB { get; set; }
    public double UsedGB { get; set; }
    public double AvailableGB { get; set; }
    public double UsagePercent { get; set; }
    public List<RamUsagePoint> UsageHistory { get; set; } = new();
    public List<ProcessInfo> TopProcesses { get; set; } = new();
}

public class RamUsagePoint
{
    public DateTime Time { get; set; }
    public double UsagePercent { get; set; }
}
