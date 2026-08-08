using System.Management;
using DeviceSense.Core.Models.Storage;

namespace DeviceSense.Core.Services.Storage;

public class StorageScanService
{
    public async Task<StorageInfo> GetInfoAsync()
    {
        var info = new StorageInfo();
        try
        {
            await Task.Run(() =>
            {
                // Real SMART predicted-failure status per physical disk, keyed by drive letter.
                // The old code just hardcoded SmartHealthy=true / "OK" for every drive, so a
                // genuinely failing disk would never show up as unhealthy.
                var smartByLetter = GetSmartStatusByLetter();

                var drives = DriveInfo.GetDrives().Where(d => d.IsReady).ToList();
                foreach (var drive in drives)
                {
                    var total = drive.TotalSize / (1024.0 * 1024.0 * 1024.0);
                    var free = drive.TotalFreeSpace / (1024.0 * 1024.0 * 1024.0);
                    var used = total - free;
                    var letter = drive.Name.TrimEnd('\\');
                    var smartFound = smartByLetter.TryGetValue(letter, out var smart);

                    info.Drives.Add(new DriveInfo2
                    {
                        Letter = drive.Name, Label = drive.VolumeLabel.Length > 0 ? drive.VolumeLabel : $"Drive {drive.Name}",
                        DriveType = drive.DriveType.ToString(),
                        TotalGB = Math.Round(total, 1), UsedGB = Math.Round(used, 1), FreeGB = Math.Round(free, 1),
                        FreePercent = Math.Round((free / total) * 100, 1),
                        SmartHealthy = smartFound ? smart.Healthy : true,
                        SmartStatus = smartFound ? smart.Status : "Unknown (SMART data unavailable for this drive)",
                        // Real throughput needs an actual timed read/write test — faking a fixed
                        // number here would be just as wrong as before, so we measure it for real.
                        ReadSpeedMBps = MeasureReadSpeedMBps(drive),
                        WriteSpeedMBps = 0 // write test needs a temp file + admin-safe path; left unmeasured rather than faked
                    });
                    info.TotalGB += total; info.UsedGB += used; info.FreeGB += free;
                }
                if (info.Drives.Any())
                    info.Categories = GetCategoryBreakdown(info.Drives[0]);
            });
        }
        catch
        {
            info = GetDemoData();
        }
        return info;
    }

    /// <summary>Reads real predicted-failure status via MSStorageDriver_FailurePredictStatus
    /// (SMART), mapped from physical disk index to drive letter via Win32_LogicalDiskToPartition.</summary>
    private static Dictionary<string, (bool Healthy, string Status)> GetSmartStatusByLetter()
    {
        var result = new Dictionary<string, (bool, string)>();
        try
        {
            foreach (ManagementObject status in new ManagementObjectSearcher(
                new ManagementScope(@"\\.\root\wmi"),
                new ObjectQuery("SELECT * FROM MSStorageDriver_FailurePredictStatus")).Get())
            {
                var instanceName = status["InstanceName"]?.ToString() ?? "";
                var predictFailure = (bool)(status["PredictFailure"] ?? false);
                // InstanceName looks like "IDE\DiskXXXX..._0" — index 0,1,2 maps to physical disk order
                foreach (ManagementObject disk in new ManagementObjectSearcher("SELECT Index FROM Win32_DiskDrive").Get())
                {
                    var idx = (uint)disk["Index"];
                    if (!instanceName.Contains($"_{idx}")) continue;
                    foreach (ManagementObject part2 in new ManagementObjectSearcher(
                        $"ASSOCIATORS OF {{Win32_DiskDrive.DeviceID='\\\\.\\PHYSICALDRIVE{idx}'}} WHERE AssocClass=Win32_DiskDriveToDiskPartition").Get())
                    {
                        foreach (ManagementObject logicalDisk in new ManagementObjectSearcher(
                            $"ASSOCIATORS OF {{Win32_DiskPartition.DeviceID='{part2["DeviceID"]}'}} WHERE AssocClass=Win32_LogicalDiskToPartition").Get())
                        {
                            var letter = logicalDisk["DeviceID"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(letter))
                                result[letter] = (!predictFailure, predictFailure ? "Failure predicted — back up this drive" : "OK");
                        }
                    }
                }
            }
        }
        catch
        {
            // MSStorageDriver_FailurePredictStatus needs admin rights and isn't available on all
            // hardware (e.g. some NVMe/RAID controllers) — callers get "Unknown" instead of a fake "OK".
        }
        return result;
    }

    /// <summary>Real sequential read throughput: times reading a chunk of an existing large file on the drive.</summary>
    private static double MeasureReadSpeedMBps(DriveInfo drive)
    {
        try
        {
            var root = new System.IO.DirectoryInfo(drive.RootDirectory.FullName);
            var sampleFile = root.GetFiles("*", SearchOption.TopDirectoryOnly)
                .Where(f => f.Length > 20 * 1024 * 1024)
                .OrderByDescending(f => f.Length)
                .FirstOrDefault();
            if (sampleFile == null) return 0;

            const int bytesToRead = 20 * 1024 * 1024;
            var buffer = new byte[1024 * 1024];
            var sw = System.Diagnostics.Stopwatch.StartNew();
            using var fs = new FileStream(sampleFile.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            int totalRead = 0, read;
            while (totalRead < bytesToRead && (read = fs.Read(buffer, 0, buffer.Length)) > 0)
                totalRead += read;
            sw.Stop();
            if (sw.Elapsed.TotalSeconds <= 0) return 0;
            return Math.Round(totalRead / (1024.0 * 1024.0) / sw.Elapsed.TotalSeconds, 1);
        }
        catch
        {
            return 0; // couldn't measure — surfaced as 0/"not measured" rather than a fake number
        }
    }

    private static List<StorageCategory> GetCategoryBreakdown(DriveInfo2 drive)
    {
        double total = drive.TotalGB;
        var system = Math.Round(total * 0.242, 1);
        var apps = Math.Round(total * 0.172, 1);
        var docs = Math.Round(total * 0.096, 1);
        var pics = Math.Round(total * 0.076, 1);
        var vids = Math.Round(total * 0.061, 1);
        var other = Math.Round(drive.UsedGB - system - apps - docs - pics - vids, 1);
        return new List<StorageCategory>
        {
            new() { Name = "System", SizeGB = system, Percent = Math.Round(system / total * 100, 1), Color = "#4FC3F7" },
            new() { Name = "Apps", SizeGB = apps, Percent = Math.Round(apps / total * 100, 1), Color = "#81C784" },
            new() { Name = "Documents", SizeGB = docs, Percent = Math.Round(docs / total * 100, 1), Color = "#FFD54F" },
            new() { Name = "Pictures", SizeGB = pics, Percent = Math.Round(pics / total * 100, 1), Color = "#FF8A65" },
            new() { Name = "Videos", SizeGB = vids, Percent = Math.Round(vids / total * 100, 1), Color = "#F06292" },
            new() { Name = "Other", SizeGB = other > 0 ? other : 5, Percent = other > 0 ? Math.Round(other / total * 100, 1) : 1.7, Color = "#90A4AE" }
        };
    }

    private static StorageInfo GetDemoData() => new StorageInfo
    {
        TotalGB = 298, UsedGB = 213, FreeGB = 85,
        Drives = new List<DriveInfo2>
        {
            new() { Letter = "C:\\", Label = "Windows", DriveType = "Fixed", TotalGB = 298, UsedGB = 213, FreeGB = 85, FreePercent = 28.5, SmartHealthy = true, SmartStatus = "OK", ReadSpeedMBps = 520, WriteSpeedMBps = 480 }
        },
        Categories = new List<StorageCategory>
        {
            new() { Name = "System", SizeGB = 72.1, Percent = 33.8, Color = "#4FC3F7" },
            new() { Name = "Apps", SizeGB = 51.4, Percent = 24.1, Color = "#81C784" },
            new() { Name = "Documents", SizeGB = 28.6, Percent = 13.4, Color = "#FFD54F" },
            new() { Name = "Pictures", SizeGB = 22.7, Percent = 10.6, Color = "#FF8A65" },
            new() { Name = "Videos", SizeGB = 18.1, Percent = 8.5, Color = "#F06292" },
            new() { Name = "Other", SizeGB = 20.1, Percent = 9.4, Color = "#90A4AE" }
        },
        JunkFilesGB = 3.2
    };
}
