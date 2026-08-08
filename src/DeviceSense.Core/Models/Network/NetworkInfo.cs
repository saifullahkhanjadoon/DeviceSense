namespace DeviceSense.Core.Models.Network;

public class NetworkInfo
{
    public double DownloadMbps { get; set; }
    public double UploadMbps { get; set; }
    public double PingMs { get; set; }
    public string WifiSsid { get; set; } = string.Empty;
    public double WifiSignalPercent { get; set; }
    public double WifiSignalDbm { get; set; }
    public string WifiQuality { get; set; } = string.Empty;
    public List<AppBandwidthUsage> AppUsages { get; set; } = new();
    public List<NetworkSpeedPoint> SpeedHistory { get; set; } = new();
    public double TodayDownloadGB { get; set; }
    public double TodayUploadGB { get; set; }
}

public class AppBandwidthUsage
{
    public string AppName { get; set; } = string.Empty;
    public string IconPath { get; set; } = string.Empty;
    public double DownloadMB { get; set; }
    public double UploadMB { get; set; }
    public double TotalMB { get; set; }
}

public class NetworkSpeedPoint
{
    public DateTime Time { get; set; }
    public double DownloadMbps { get; set; }
    public double UploadMbps { get; set; }
}
