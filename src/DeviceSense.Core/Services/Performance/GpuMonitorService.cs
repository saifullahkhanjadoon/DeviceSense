using System.Management;
using LibreHardwareMonitor.Hardware;
using DeviceSense.Core.Models.Performance;

namespace DeviceSense.Core.Services.Performance;

public class GpuMonitorService : IDisposable
{
    private readonly Computer _computer;
    private bool _disposed;

    public GpuMonitorService()
    {
        _computer = new Computer { IsGpuEnabled = true };
        try { _computer.Open(); } catch { }
    }

    public async Task<GpuInfo> GetInfoAsync()
    {
        var info = new GpuInfo();
        try
        {
            await Task.Run(() =>
            {
                try
                {
                    _computer.Accept(new UpdateVisitor());
                    foreach (var hw in _computer.Hardware.Where(h => h.HardwareType is HardwareType.GpuAmd or HardwareType.GpuNvidia or HardwareType.GpuIntel))
                    {
                        info.Name = hw.Name;
                        double? gpuCoreTemp = null;
                        double? gpuFallbackTemp = null;
                        foreach (var sensor in hw.Sensors)
                        {
                            if (sensor.SensorType == SensorType.Load && sensor.Name.Contains("Core", StringComparison.OrdinalIgnoreCase)) info.UsagePercent = Math.Round(sensor.Value ?? 0, 1);
                            if (sensor.SensorType == SensorType.Temperature)
                            {
                                // BUGFIX: pehle yahan jo bhi Temperature sensor PEHLE mil jata tha
                                // (Hot Spot / Memory Junction / VRAM temp) wahi le liya jata tha,
                                // jiski wajah se GPU temp galat/inconsistent dikh raha tha.
                                // Ab "Core" naam wala sensor specifically prefer karte hain,
                                // jaisa CPU ke liye "Package" sensor prefer hota hai.
                                gpuFallbackTemp ??= Math.Round(sensor.Value ?? 0, 1);
                                if (sensor.Name.Contains("Core", StringComparison.OrdinalIgnoreCase))
                                    gpuCoreTemp = Math.Round(sensor.Value ?? 0, 1);
                            }
                            if (sensor.SensorType == SensorType.Clock && sensor.Name.Contains("Core", StringComparison.OrdinalIgnoreCase)) info.CoreClockMHz = Math.Round(sensor.Value ?? 0, 0);
                            if (sensor.SensorType == SensorType.Clock && sensor.Name.Contains("Memory", StringComparison.OrdinalIgnoreCase)) info.MemoryClockMHz = Math.Round(sensor.Value ?? 0, 0);
                            if (sensor.SensorType == SensorType.SmallData && sensor.Name.Contains("Memory Used", StringComparison.OrdinalIgnoreCase)) info.MemoryUsedMB = Math.Round(sensor.Value ?? 0, 0);
                            if (sensor.SensorType == SensorType.Control && sensor.Name.Contains("Fan", StringComparison.OrdinalIgnoreCase)) info.FanSpeedPercent = Math.Round(sensor.Value ?? 0, 0);
                            if (sensor.SensorType == SensorType.Power && info.PowerWatts == 0) info.PowerWatts = Math.Round(sensor.Value ?? 0, 1);
                        }
                        info.TemperatureCelsius = gpuCoreTemp ?? gpuFallbackTemp ?? 0;
                        break;
                    }
                }
                catch { }

                foreach (ManagementObject obj in new ManagementObjectSearcher("SELECT * FROM Win32_VideoController").Get())
                {
                    if (string.IsNullOrEmpty(info.Name)) info.Name = obj["Name"]?.ToString() ?? "GPU";
                    var ram = obj["AdapterRAM"] is null ? 0 : Convert.ToDouble(obj["AdapterRAM"]);
                    if (ram > 0) info.MemoryTotalMB = Math.Round(ram / (1024 * 1024), 0);
                    break;
                }
            });
        }
        catch
        {
            info = GetDemoData();
        }
        if (string.IsNullOrWhiteSpace(info.Name)) info = GetDemoData();
        return info;
    }

    private static GpuInfo GetDemoData() => new()
    {
        Name = "NVIDIA MX450 2GB",
        UsagePercent = 18,
        TemperatureCelsius = 49,
        MemoryUsedMB = 720,
        MemoryTotalMB = 2048,
        CoreClockMHz = 1395,
        MemoryClockMHz = 5001,
        FanSpeedPercent = 24,
        PowerWatts = 9.5
    };

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        try { _computer.Close(); } catch { }
    }
}
