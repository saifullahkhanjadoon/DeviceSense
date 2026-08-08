using CommunityToolkit.Mvvm.ComponentModel;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Software;

namespace DeviceSense.UI.ViewModels;

public partial class SoftwareViewModel : ObservableObject
{
    [ObservableProperty] private SoftwareInventoryInfo? _software;
    [ObservableProperty] private int _totalApps;
    [ObservableProperty] private double _totalSizeGb;
    [ObservableProperty] private int _outdatedApps;

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        Software = snapshot.Software;
        TotalApps = Software?.TotalApps ?? 0;
        TotalSizeGb = Software?.TotalSizeGB ?? 0;
        OutdatedApps = Software?.InstalledApps.Count(a => a.IsOutdated) ?? 0;
    }
}
