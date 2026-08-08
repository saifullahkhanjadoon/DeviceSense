using System.Windows.Controls;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class NetworkView : UserControl
{
    public NetworkView() { InitializeComponent(); }

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not NetworkViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);
        var net = snapshot.Network;
        if (net == null) return;
        DownloadSpeed.Text = net.DownloadMbps.ToString("F1");
        UploadSpeed.Text = net.UploadMbps.ToString("F1");
        PingValue.Text = net.PingMs.ToString("F0");
        WifiSignalPct.Text = $"{net.WifiSignalPercent:F0}%";
        WifiSsidLabel.Text = net.WifiSsid;
        AppBandwidthPanel.ItemsSource = net.AppUsages;
    }
}
