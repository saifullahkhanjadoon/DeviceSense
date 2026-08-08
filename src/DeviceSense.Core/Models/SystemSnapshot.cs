using DeviceSense.Core.Models.Performance;
using DeviceSense.Core.Models.Storage;
using DeviceSense.Core.Models.Battery;
using DeviceSense.Core.Models.Network;
using DeviceSense.Core.Models.Security;
using DeviceSense.Core.Models.SystemHealth;
using DeviceSense.Core.Models.Peripherals;
using DeviceSense.Core.Models.Software;

namespace DeviceSense.Core.Models;

public class SystemSnapshot
{
    public DateTime CapturedAt { get; set; } = DateTime.Now;
    public CpuInfo? Cpu { get; set; }
    public RamInfo? Ram { get; set; }
    public GpuInfo? Gpu { get; set; }
    public StorageInfo? Storage { get; set; }
    public BatteryInfo? Battery { get; set; }
    public NetworkInfo? Network { get; set; }
    public SecurityInfo? Security { get; set; }
    public SystemHealthInfo? SystemHealth { get; set; }
    public PeripheralsInfo? Peripherals { get; set; }
    public SoftwareInventoryInfo? Software { get; set; }
    public List<Insight> Insights { get; set; } = new();
    public double OverallHealthScore { get; set; }
    public TimeSpan Uptime { get; set; }
}
