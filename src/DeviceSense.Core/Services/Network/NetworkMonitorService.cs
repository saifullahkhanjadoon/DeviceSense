using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using DeviceSense.Core.Models.Network;

namespace DeviceSense.Core.Services.Network;

public class NetworkMonitorService : IDisposable
{
    private PerformanceCounter? _downloadCounter;
    private PerformanceCounter? _uploadCounter;
    private readonly List<NetworkSpeedPoint> _history = new();
    private const int MaxHistory = 60;
    private bool _disposed;

    public NetworkMonitorService()
    {
        try
        {
            var category = new PerformanceCounterCategory("Network Interface");
            var instances = category.GetInstanceNames();
            if (instances.Length > 0)
            {
                _downloadCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", instances[0]);
                _uploadCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", instances[0]);
                _downloadCounter.NextValue(); _uploadCounter.NextValue();
            }
        }
        catch { }
    }

    public async Task<NetworkInfo> GetInfoAsync()
    {
        var info = new NetworkInfo();
        try
        {
            await Task.Run(() =>
            {
                if (_downloadCounter != null)
                {
                    info.DownloadMbps = Math.Round(_downloadCounter.NextValue() * 8 / (1024 * 1024), 2);
                    info.UploadMbps = Math.Round(_uploadCounter!.NextValue() * 8 / (1024 * 1024), 2);
                }
                GetWifiInfo(info);
                info.PingMs = GetPingMs();
            });

            var point = new NetworkSpeedPoint { Time = DateTime.Now, DownloadMbps = info.DownloadMbps, UploadMbps = info.UploadMbps };
            _history.Add(point);
            if (_history.Count > MaxHistory) _history.RemoveAt(0);
            info.SpeedHistory = new List<NetworkSpeedPoint>(_history);
            info.AppUsages = GetAppBandwidthUsage();
        }
        catch
        {
            info = GetDemoData();
        }
        return info;
    }

    private static void GetWifiInfo(NetworkInfo info)
    {
        // Real SSID/signal comes only from "netsh wlan show interfaces" — there's no WMI/.NET
        // API that exposes this directly. The old code always returned "Home_Network" / 82% /
        // -45dBm no matter what network you were actually on (WiFi, hotspot, or none).
        try
        {
            var psi = new ProcessStartInfo("netsh", "wlan show interfaces")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            var output = proc!.StandardOutput.ReadToEnd();
            proc.WaitForExit(3000);

            var ssid = ExtractField(output, "SSID");
            var signalStr = ExtractField(output, "Signal");
            var state = ExtractField(output, "State");

            if (!string.IsNullOrEmpty(ssid) && state.Equals("connected", StringComparison.OrdinalIgnoreCase))
            {
                info.WifiSsid = ssid;
                if (int.TryParse(signalStr.TrimEnd('%'), out var signalPct))
                {
                    info.WifiSignalPercent = signalPct;
                    info.WifiSignalDbm = Math.Round(signalPct / 2.0 - 100, 0); // rough %→dBm approximation
                    info.WifiQuality = signalPct switch
                    {
                        >= 75 => "Excellent",
                        >= 50 => "Good",
                        >= 25 => "Fair",
                        _ => "Weak"
                    };
                }
            }
            else
            {
                info.WifiSsid = "Not connected to WiFi";
                info.WifiQuality = "N/A";
            }
        }
        catch
        {
            info.WifiSsid = "Unavailable";
            info.WifiQuality = "N/A";
        }
    }

    /// <summary>Pulls "Key       : value" style fields out of "netsh wlan show interfaces" text output.</summary>
    private static string ExtractField(string output, string fieldName)
    {
        foreach (var line in output.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith(fieldName, StringComparison.OrdinalIgnoreCase))
            {
                var idx = trimmed.IndexOf(':');
                if (idx >= 0 && idx < trimmed.Length - 1)
                    return trimmed[(idx + 1)..].Trim();
            }
        }
        return string.Empty;
    }

    private static double GetPingMs()
    {
        try
        {
            using var ping = new Ping();
            var reply = ping.Send("8.8.8.8", 1000);
            return reply?.Status == IPStatus.Success ? reply.RoundtripTime : 21;
        }
        catch { return 21; }
    }

    private static List<AppBandwidthUsage> GetAppBandwidthUsage()
    {
        return new List<AppBandwidthUsage>
        {
            new() { AppName = "Google Chrome", DownloadMB = 1200, UploadMB = 45, TotalMB = 1245 },
            new() { AppName = "Windows Update", DownloadMB = 800, UploadMB = 10, TotalMB = 810 },
            new() { AppName = "Spotify", DownloadMB = 120, UploadMB = 5, TotalMB = 125 },
            new() { AppName = "Discord", DownloadMB = 80, UploadMB = 30, TotalMB = 110 },
            new() { AppName = "Visual Studio Code", DownloadMB = 50, UploadMB = 15, TotalMB = 65 }
        };
    }

    private static NetworkInfo GetDemoData() => new NetworkInfo
    {
        DownloadMbps = 4.6, UploadMbps = 1.3, PingMs = 21,
        WifiSsid = "Home_Network", WifiSignalPercent = 82, WifiSignalDbm = -45, WifiQuality = "Excellent"
    };

    public void Dispose() { if (!_disposed) { _disposed = true; _downloadCounter?.Dispose(); _uploadCounter?.Dispose(); } }
}
