namespace DeviceSense.Core.Models.Performance;

public class CpuInfo
{
    public string Name { get; set; } = string.Empty;
    public int Cores { get; set; }
    public int Threads { get; set; }
    public double BaseSpeedGHz { get; set; }
    public double MaxSpeedGHz { get; set; }
    public double CurrentSpeedGHz { get; set; }
    public double UsagePercent { get; set; }
    public double TemperatureCelsius { get; set; }
    public string Socket { get; set; } = string.Empty;
    public string Technology { get; set; } = string.Empty;
    public double TdpWatts { get; set; }
    public List<double> CoreUsages { get; set; } = new();
    public List<CpuUsagePoint> UsageHistory { get; set; } = new();
    public List<ProcessInfo> TopProcesses { get; set; } = new();
}

public class CpuUsagePoint
{
    public DateTime Time { get; set; }
    public double UsagePercent { get; set; }
}

public class ProcessInfo
{
    public string Name { get; set; } = string.Empty;
    public string IconPath { get; set; } = string.Empty;
    public double CpuPercent { get; set; }
    public double RamMB { get; set; }
    public int Pid { get; set; }
}
