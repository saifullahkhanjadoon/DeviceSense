using System.Windows.Controls;
using System.Windows.Media;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class SecurityView : UserControl
{
    public SecurityView() { InitializeComponent(); }

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not SecurityViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);
        var sec = snapshot.Security;
        if (sec == null) return;
        DefenderStatus.Text = sec.DefenderEnabled ? "Active" : "Disabled";
        DefenderStatus.Foreground = sec.DefenderEnabled ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : new SolidColorBrush(Color.FromRgb(244, 67, 54));
        DefenderScanTime.Text = $"Last scan: {(DateTime.Now - sec.LastDefenderScan).TotalHours:F0} hours ago";
        FirewallStatus.Text = sec.FirewallEnabled ? "Active" : "Disabled";
        FirewallStatus.Foreground = sec.FirewallEnabled ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : new SolidColorBrush(Color.FromRgb(244, 67, 54));
        OutdatedDriversText.Text = $"{sec.OutdatedDriverCount} outdated";
        OutdatedDriversText.Foreground = sec.OutdatedDriverCount > 0 ? new SolidColorBrush(Color.FromRgb(255, 152, 0)) : new SolidColorBrush(Color.FromRgb(76, 175, 80));
        DriversPanel.ItemsSource = sec.Drivers.Take(8).ToList();
    }
}
