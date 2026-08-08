using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Net;
using DeviceSense.Core.Models.Network;
using DeviceSense.Core.Services.Admin;

namespace DeviceSense.UI.ViewModels;

public partial class AdminViewModel : ObservableObject
{
    private readonly AdminMonitorService _adminService;
    private readonly AgentHostService _agentHost;
    private System.Threading.Timer? _pollTimer;

    [ObservableProperty] private bool _agentModeEnabled;
    [ObservableProperty] private string _agentStatusText = "Agent mode is off";
    [ObservableProperty] private string _localIpText = "—";
    [ObservableProperty] private string _newDeviceName = string.Empty;
    [ObservableProperty] private string _newDeviceIp = string.Empty;
    [ObservableProperty] private string _newDevicePort = "5577";
    [ObservableProperty] private bool _isRefreshing;
    [ObservableProperty] private string _toggleAgentButtonLabel = "Enable Agent Mode";
    [ObservableProperty] private bool _showLocalOnlyWarning;

    public ObservableCollection<RemoteDevice> Devices { get; } = new();

    public AdminViewModel(AdminMonitorService adminService, AgentHostService agentHost)
    {
        _adminService = adminService;
        _agentHost = agentHost;
        LocalIpText = GetLocalIp();
    }

    public void StartAutoRefresh()
    {
        _pollTimer = new System.Threading.Timer(async _ =>
        {
            await System.Windows.Application.Current.Dispatcher.InvokeAsync(async () => await RefreshAllAsync());
        }, null, TimeSpan.FromSeconds(8), TimeSpan.FromSeconds(8));
    }

    /// <summary>Called once at app launch to silently turn Agent Mode on — no button click
    /// needed. This is what makes "PC boots up -> Admin can already see it" work.</summary>
    public void AutoEnableAgentMode()
    {
        if (AgentModeEnabled) return;
        try
        {
            var result = _agentHost.Start(5577);
            AgentModeEnabled = _agentHost.IsRunning;
            AgentStatusText = AgentModeEnabled
                ? $"Agent mode ON (auto-started) — reachable at http://{LocalIpText}:5577/snapshot"
                : $"Agent mode off: {result}";
            ToggleAgentButtonLabel = AgentModeEnabled ? "Disable Agent Mode" : "Enable Agent Mode";
            ShowLocalOnlyWarning = AgentModeEnabled && !_agentHost.IsLanReachable;
        }
        catch (Exception ex)
        {
            // Agent mode is a bonus feature — it must never be allowed to take the whole app down.
            AgentModeEnabled = false;
            AgentStatusText = $"Agent mode off: {ex.Message}";
        }
    }

    [RelayCommand]
    public void ToggleAgentMode()
    {
        if (AgentModeEnabled)
        {
            _agentHost.Stop();
            AgentModeEnabled = false;
            AgentStatusText = "Agent mode is off";
            ToggleAgentButtonLabel = "Enable Agent Mode";
        }
        else
        {
            var result = _agentHost.Start(5577);
            AgentModeEnabled = _agentHost.IsRunning;
            AgentStatusText = AgentModeEnabled
                ? $"Agent mode ON — reachable at http://{LocalIpText}:5577/snapshot"
                : $"Failed to start: {result}";
            ToggleAgentButtonLabel = AgentModeEnabled ? "Disable Agent Mode" : "Enable Agent Mode";
            ShowLocalOnlyWarning = AgentModeEnabled && !_agentHost.IsLanReachable;
        }
    }

    [RelayCommand]
    public void AddDevice()
    {
        if (string.IsNullOrWhiteSpace(NewDeviceIp)) return;
        int.TryParse(NewDevicePort, out var port);
        if (port <= 0) port = 5577;
        var device = _adminService.AddDevice(NewDeviceName, NewDeviceIp.Trim(), port);
        Devices.Add(device);
        NewDeviceName = string.Empty;
        NewDeviceIp = string.Empty;
        NewDevicePort = "5577";
        _ = RefreshAllAsync();
    }

    [RelayCommand]
    public void RemoveDevice(RemoteDevice device)
    {
        _adminService.RemoveDevice(device.Id);
        Devices.Remove(device);
    }

    [RelayCommand]
    public async Task RefreshAllAsync()
    {
        if (IsRefreshing || Devices.Count == 0) return;
        try
        {
            IsRefreshing = true;
            await _adminService.RefreshAllAsync();
            // Force UI refresh of bound items (RemoteDevice isn't itself observable in this prototype)
            for (int i = 0; i < Devices.Count; i++)
            {
                var d = Devices[i];
                Devices[i] = d;
            }
        }
        finally { IsRefreshing = false; }
    }

    private static string GetLocalIp()
    {
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    return ip.ToString();
        }
        catch { }
        return "127.0.0.1";
    }
}
