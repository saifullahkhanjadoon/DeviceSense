using CommunityToolkit.Mvvm.ComponentModel;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Peripherals;

namespace DeviceSense.UI.ViewModels;

public partial class PeripheralsViewModel : ObservableObject
{
    [ObservableProperty] private PeripheralsInfo? _peripherals;
    [ObservableProperty] private int _deviceCount;
    [ObservableProperty] private int _usbCount;
    [ObservableProperty] private int _bluetoothCount;

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        Peripherals = snapshot.Peripherals;
        DeviceCount = Peripherals?.Devices.Count ?? 0;
        UsbCount = Peripherals?.ConnectedUsbCount ?? 0;
        BluetoothCount = Peripherals?.BluetoothCount ?? 0;
    }
}
