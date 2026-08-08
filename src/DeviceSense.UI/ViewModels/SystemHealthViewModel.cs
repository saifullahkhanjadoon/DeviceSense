using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.SystemHealth;
using DeviceSense.Core.Helpers;

namespace DeviceSense.UI.ViewModels;

public partial class SystemHealthViewModel : ObservableObject
{
    [ObservableProperty] private SystemHealthInfo? _sysHealth;

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        SysHealth = snapshot.SystemHealth;
    }

    [RelayCommand]
    public void ToggleStartupApp(StartupApp app)
    {
        try
        {
            var keyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
            if (app.IsEnabled)
            {
                RegistryHelper.DeleteValue(RegistryHive.CurrentUser, keyPath, app.Name);
                app.IsEnabled = false;
            }
            OnPropertyChanged(nameof(SysHealth));
        }
        catch { }
    }
}
