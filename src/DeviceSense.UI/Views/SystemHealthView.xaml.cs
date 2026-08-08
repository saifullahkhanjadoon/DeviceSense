using System.Windows;
using System.Windows.Controls;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class SystemHealthView : UserControl
{
    public SystemHealthView() { InitializeComponent(); }

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not SystemHealthViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);
        var sh = snapshot.SystemHealth;
        if (sh == null) return;
        UptimeText.Text = $"{(int)sh.Uptime.TotalDays}d {sh.Uptime.Hours}h {sh.Uptime.Minutes}m";
        LastBootText.Text = $"Last boot: {sh.LastBootTime:dd MMM yyyy HH:mm}";
        StartupImpactText.Text = $"Total boot impact: {sh.TotalStartupImpactSeconds:F0}s";
        StartupPanel.ItemsSource = sh.StartupApps;
        if (sh.RecentCrashes.Any())
        {
            CrashPanel.ItemsSource = sh.RecentCrashes;
            NoCrashesText.Visibility = Visibility.Collapsed;
        }
        else
        {
            NoCrashesText.Visibility = Visibility.Visible;
        }
    }
}
