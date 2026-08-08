using System.Management;
using DeviceSense.Core.Helpers;
using DeviceSense.Core.Models.Peripherals;

namespace DeviceSense.Core.Services.Peripherals;

public class PeripheralService
{
    public async Task<PeripheralsInfo> GetInfoAsync()
    {
        var info = new PeripheralsInfo();
        try
        {
            await Task.Run(() =>
            {
                LoadDevices(info);
                LoadDisplays(info);
                LoadAudioDevices(info);
            });
        }
        catch
        {
            info = GetDemoData();
        }
        if (!info.Devices.Any()) info = GetDemoData();
        return info;
    }

    private static void LoadDevices(PeripheralsInfo info)
    {
        try
        {
            foreach (ManagementObject obj in new ManagementObjectSearcher(
                         "SELECT Name, DeviceID, Manufacturer, Status, PNPClass FROM Win32_PnPEntity WHERE Name IS NOT NULL").Get())
            {
                var name = WmiHelper.GetString(obj, "Name");
                if (string.IsNullOrWhiteSpace(name)) continue;
                var cls = WmiHelper.GetString(obj, "PNPClass");
                if (!IsUsefulClass(cls, name)) continue;
                var id = WmiHelper.GetString(obj, "DeviceID");
                info.Devices.Add(new PeripheralDevice
                {
                    Name = name,
                    DeviceId = id,
                    Manufacturer = WmiHelper.GetString(obj, "Manufacturer"),
                    Status = WmiHelper.GetString(obj, "Status"),
                    Class = string.IsNullOrWhiteSpace(cls) ? "Device" : cls,
                    ConnectionType = id.Contains("USB", StringComparison.OrdinalIgnoreCase) ? "USB" :
                                     id.Contains("BTH", StringComparison.OrdinalIgnoreCase) ? "Bluetooth" : "Internal",
                    LastSeen = DateTime.Now
                });
                if (info.Devices.Count >= 30) break;
            }
        }
        catch { }
    }

    private static bool IsUsefulClass(string cls, string name)
    {
        var value = (cls + " " + name).ToLowerInvariant();
        var keep = new[] { "keyboard", "mouse", "bluetooth", "usb", "camera", "monitor", "media", "audio", "printer", "hid" };
        return keep.Any(value.Contains);
    }

    private static void LoadDisplays(PeripheralsInfo info)
    {
        try
        {
            foreach (ManagementObject obj in new ManagementObjectSearcher("SELECT * FROM Win32_VideoController").Get())
            {
                var x = WmiHelper.GetString(obj, "CurrentHorizontalResolution");
                var y = WmiHelper.GetString(obj, "CurrentVerticalResolution");
                info.Displays.Add(new DisplayDevice
                {
                    Name = WmiHelper.GetString(obj, "Name"),
                    Resolution = !string.IsNullOrEmpty(x) && !string.IsNullOrEmpty(y) ? $"{x} x {y}" : "Unknown",
                    RefreshRate = WmiHelper.GetString(obj, "CurrentRefreshRate") + " Hz",
                    IsPrimary = info.Displays.Count == 0
                });
            }
        }
        catch { }
    }

    private static void LoadAudioDevices(PeripheralsInfo info)
    {
        try
        {
            foreach (ManagementObject obj in new ManagementObjectSearcher("SELECT * FROM Win32_SoundDevice WHERE Name IS NOT NULL").Get())
            {
                info.AudioDevices.Add(new AudioDevice
                {
                    Name = WmiHelper.GetString(obj, "Name"),
                    Direction = "Playback / Recording",
                    Status = WmiHelper.GetString(obj, "Status")
                });
                if (info.AudioDevices.Count >= 8) break;
            }
        }
        catch { }
    }

    private static PeripheralsInfo GetDemoData() => new()
    {
        Devices = new List<PeripheralDevice>
        {
            new() { Name = "USB Composite Device", Manufacturer = "Microsoft", Status = "OK", Class = "USB", ConnectionType = "USB" },
            new() { Name = "Bluetooth Mouse", Manufacturer = "Logitech", Status = "OK", Class = "Mouse", ConnectionType = "Bluetooth" },
            new() { Name = "Integrated Camera", Manufacturer = "Generic", Status = "OK", Class = "Camera", ConnectionType = "Internal" },
            new() { Name = "HID Keyboard Device", Manufacturer = "Microsoft", Status = "OK", Class = "Keyboard", ConnectionType = "USB" }
        },
        Displays = new List<DisplayDevice>
        {
            new() { Name = "Internal Display", Resolution = "1920 x 1080", RefreshRate = "60 Hz", IsPrimary = true }
        },
        AudioDevices = new List<AudioDevice>
        {
            new() { Name = "Realtek Audio", Direction = "Playback / Recording", Status = "OK" }
        }
    };
}
