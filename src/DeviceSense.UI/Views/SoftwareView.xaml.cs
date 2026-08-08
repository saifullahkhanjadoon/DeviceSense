using System.Windows.Controls;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class SoftwareView : UserControl
{
    public SoftwareView() => InitializeComponent();

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not SoftwareViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);
        var info = snapshot.Software;
        if (info == null) return;
        TotalAppsText.Text = info.TotalApps.ToString();
        TotalSizeText.Text = $"{info.TotalSizeGB:F1} GB";
        OutdatedAppsText.Text = info.InstalledApps.Count(a => a.IsOutdated).ToString();
        LargestAppsPanel.ItemsSource = info.LargestApps;
        RecentAppsPanel.ItemsSource = info.RecentlyInstalled;
    }
}
