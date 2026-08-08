using CommunityToolkit.Mvvm.ComponentModel;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Security;

namespace DeviceSense.UI.ViewModels;

public partial class SecurityViewModel : ObservableObject
{
    [ObservableProperty] private SecurityInfo? _security;

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        Security = snapshot.Security;
    }
}
