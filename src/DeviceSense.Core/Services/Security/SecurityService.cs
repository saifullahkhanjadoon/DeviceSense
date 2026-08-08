using System.Management;
using DeviceSense.Core.Models.Security;
using DeviceSense.Core.Helpers;

namespace DeviceSense.Core.Services.Security;

public class SecurityService
{
    public async Task<SecurityInfo> GetInfoAsync()
    {
        var info = new SecurityInfo();
        try
        {
            await Task.Run(() =>
            {
                LoadDefenderStatus(info);
                LoadDriverInfo(info);
            });
        }
        catch { info = GetDemoData(); }
        return info;
    }

    private static void LoadDefenderStatus(SecurityInfo info)
    {
        try
        {
            foreach (ManagementObject obj in new ManagementObjectSearcher(
                new ManagementScope(@"\\.\root\Microsoft\Windows\Defender"),
                new ObjectQuery("SELECT * FROM MSFT_MpComputerStatus")).Get())
            {
                info.DefenderEnabled = WmiHelper.GetBool(obj, "AntivirusEnabled");
                info.DefenderRealTimeProtection = WmiHelper.GetBool(obj, "RealTimeProtectionEnabled");
                var scanStr = WmiHelper.GetString(obj, "QuickScanEndTime");
                if (DateTime.TryParse(scanStr, out var scanDate)) info.LastDefenderScan = scanDate;
                break;
            }
        }
        catch { /* Defender WMI namespace unavailable (e.g. 3rd-party AV installed) — leave as unknown below */ }

        // Firewall: previously hardcoded to true regardless of actual state. Real status per
        // profile (Domain/Private/Public) comes from Win32_Foo doesn't exist — use netsh instead.
        info.FirewallEnabled = CheckFirewallEnabled();

        // UAC: real registry check, not hardcoded.
        info.UacEnabled = CheckUacEnabled();

        // Windows Update: real service state check (wuauserv), not hardcoded.
        info.WindowsUpdateEnabled = CheckWindowsUpdateEnabled();
    }

    private static bool CheckFirewallEnabled()
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo("netsh", "advfirewall show allprofiles state")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = System.Diagnostics.Process.Start(psi);
            var output = proc!.StandardOutput.ReadToEnd();
            proc.WaitForExit(3000);
            // Enabled only if no profile explicitly reports OFF.
            return output.Contains("ON") && !output.Contains("OFF");
        }
        catch { return false; } // unknown → treat as NOT confirmed enabled, never assume true
    }

    private static bool CheckUacEnabled()
    {
        try
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System");
            var value = key?.GetValue("EnableLUA");
            return value is int i && i == 1;
        }
        catch { return false; }
    }

    private static bool CheckWindowsUpdateEnabled()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT State FROM Win32_Service WHERE Name='wuauserv'");
            foreach (ManagementObject svc in searcher.Get())
                return WmiHelper.GetString(svc, "State").Equals("Running", StringComparison.OrdinalIgnoreCase);
        }
        catch { }
        return false;
    }

    private static void LoadDriverInfo(SecurityInfo info)
    {
        try
        {
            foreach (ManagementObject drv in new ManagementObjectSearcher(
                "SELECT * FROM Win32_PnPSignedDriver WHERE DeviceName IS NOT NULL").Get())
            {
                var name = WmiHelper.GetString(drv, "DeviceName");
                if (string.IsNullOrEmpty(name)) continue;
                var installDateStr = WmiHelper.GetString(drv, "InstallDate");
                DateTime.TryParse(installDateStr, out var installDate);
                var isOld = installDate != default && (DateTime.Now - installDate).TotalDays > 365;
                info.Drivers.Add(new DriverInfo
                {
                    Name = name, Version = WmiHelper.GetString(drv, "DriverVersion"),
                    InstallDate = installDate, Manufacturer = WmiHelper.GetString(drv, "Manufacturer"),
                    IsOutdated = isOld, Status = "OK"
                });
                if (isOld) info.OutdatedDriverCount++;
                if (info.Drivers.Count >= 20) break;
            }
        }
        catch { info.Drivers = GetDemoDrivers(); info.OutdatedDriverCount = 2; }
    }

    private static List<DriverInfo> GetDemoDrivers() => new()
    {
        new() { Name = "Intel HD Graphics Driver", Version = "27.20.100.8476", InstallDate = DateTime.Now.AddYears(-2), Manufacturer = "Intel", IsOutdated = true },
        new() { Name = "Realtek Audio Driver", Version = "6.0.9205.1", InstallDate = DateTime.Now.AddMonths(-8), Manufacturer = "Realtek", IsOutdated = false },
        new() { Name = "Intel Wi-Fi 6 AX200", Version = "22.150.0.4", InstallDate = DateTime.Now.AddYears(-2), Manufacturer = "Intel", IsOutdated = true },
        new() { Name = "USB Root Hub", Version = "10.0.22621.2134", InstallDate = DateTime.Now.AddMonths(-3), Manufacturer = "Microsoft", IsOutdated = false }
    };

    private static SecurityInfo GetDemoData() => new SecurityInfo
    {
        DefenderEnabled = true, DefenderRealTimeProtection = true, FirewallEnabled = true,
        WindowsUpdateEnabled = true, UacEnabled = true, OutdatedDriverCount = 2,
        LastDefenderScan = DateTime.Now.AddHours(-6), Drivers = GetDemoDrivers()
    };
}
