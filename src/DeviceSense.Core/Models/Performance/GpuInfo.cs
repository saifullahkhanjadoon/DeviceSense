namespace DeviceSense.Core.Models.Performance;

public class GpuInfo
{
    public string Name { get; set; } = string.Empty;
    public double UsagePercent { get; set; }
    public double TemperatureCelsius { get; set; }
    public double MemoryUsedMB { get; set; }
    public double MemoryTotalMB { get; set; }
    public double CoreClockMHz { get; set; }
    public double MemoryClockMHz { get; set; }
    public double FanSpeedPercent { get; set; }
    public double PowerWatts { get; set; }
}
