namespace DeviceSense.Core.Models.Peripherals;

public class PeripheralsInfo
{
    public List<PeripheralDevice> Devices { get; set; } = new();
    public int ConnectedUsbCount => Devices.Count(d => d.ConnectionType.Contains("USB", StringComparison.OrdinalIgnoreCase));
    public int BluetoothCount => Devices.Count(d => d.ConnectionType.Contains("Bluetooth", StringComparison.OrdinalIgnoreCase));
    public List<DisplayDevice> Displays { get; set; } = new();
    public List<AudioDevice> AudioDevices { get; set; } = new();
}

public class PeripheralDevice
{
    public string Name { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Class { get; set; } = string.Empty;
    public string ConnectionType { get; set; } = string.Empty;
    public DateTime LastSeen { get; set; } = DateTime.Now;
}

public class DisplayDevice
{
    public string Name { get; set; } = string.Empty;
    public string Resolution { get; set; } = string.Empty;
    public string RefreshRate { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}

public class AudioDevice
{
    public string Name { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
