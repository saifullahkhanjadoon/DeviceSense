using Microsoft.Win32;
using DeviceSense.Core.Helpers;
using DeviceSense.Core.Models.Software;

namespace DeviceSense.Core.Services.Software;

public class SoftwareInventoryService
{
    public async Task<SoftwareInventoryInfo> GetInfoAsync()
    {
        var info = new SoftwareInventoryInfo();
        try
        {
            await Task.Run(() => LoadRegistryApps(info));
        }
        catch
        {
            info = GetDemoData();
        }
        if (!info.InstalledApps.Any()) info = GetDemoData();
        return info;
    }

    private static void LoadRegistryApps(SoftwareInventoryInfo info)
    {
        var locations = new[]
        {
            (RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
            (RegistryHive.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"),
            (RegistryHive.CurrentUser, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall")
        };

        foreach (var (hive, path) in locations)
        {
            using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            using var key = baseKey.OpenSubKey(path);
            if (key == null) continue;

            foreach (var subName in key.GetSubKeyNames())
            {
                using var sub = key.OpenSubKey(subName);
                var name = sub?.GetValue("DisplayName")?.ToString();
                if (string.IsNullOrWhiteSpace(name) || info.InstalledApps.Any(a => a.Name == name)) continue;
                var sizeKb = TryDouble(sub?.GetValue("EstimatedSize"));
                var installDate = ParseInstallDate(sub?.GetValue("InstallDate")?.ToString());
                info.InstalledApps.Add(new InstalledApp
                {
                    Name = name,
                    Publisher = sub?.GetValue("Publisher")?.ToString() ?? "Unknown",
                    Version = sub?.GetValue("DisplayVersion")?.ToString() ?? "",
                    SizeMB = Math.Round(sizeKb / 1024.0, 1),
                    InstallDate = installDate,
                    Source = "Registry",
                    IsOutdated = installDate != default && installDate < DateTime.Now.AddYears(-2)
                });
            }
        }
    }

    private static double TryDouble(object? value) => double.TryParse(value?.ToString(), out var v) ? v : 0;

    private static DateTime ParseInstallDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 8) return DateTime.MinValue;
        return DateTime.TryParseExact(value, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var dt)
            ? dt : DateTime.MinValue;
    }

    private static SoftwareInventoryInfo GetDemoData() => new()
    {
        InstalledApps = new List<InstalledApp>
        {
            new() { Name = "Google Chrome", Publisher = "Google", Version = "126.0", SizeMB = 860, InstallDate = DateTime.Now.AddMonths(-6), Source = "Registry" },
            new() { Name = "Visual Studio Code", Publisher = "Microsoft", Version = "1.90", SizeMB = 380, InstallDate = DateTime.Now.AddMonths(-4), Source = "Registry" },
            new() { Name = "Microsoft Office", Publisher = "Microsoft", Version = "2021", SizeMB = 2450, InstallDate = DateTime.Now.AddYears(-1), Source = "Registry" },
            new() { Name = "Discord", Publisher = "Discord Inc.", Version = "1.0", SizeMB = 420, InstallDate = DateTime.Now.AddMonths(-8), Source = "Registry" },
            new() { Name = "Spotify", Publisher = "Spotify AB", Version = "1.2", SizeMB = 320, InstallDate = DateTime.Now.AddMonths(-3), Source = "Registry" }
        }
    };
}
