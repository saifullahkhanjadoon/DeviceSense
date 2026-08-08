using System.Windows.Controls;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class PeripheralsView : UserControl
{
    public PeripheralsView() => InitializeComponent();

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not PeripheralsViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);
        var info = snapshot.Peripherals;
        if (info == null) return;
        DeviceCountText.Text = info.Devices.Count.ToString();
        UsbCountText.Text = info.ConnectedUsbCount.ToString();
        BluetoothCountText.Text = info.BluetoothCount.ToString();
        DevicesPanel.ItemsSource = info.Devices;
        DisplaysPanel.ItemsSource = info.Displays;
        AudioPanel.ItemsSource = info.AudioDevices;
    }
}
