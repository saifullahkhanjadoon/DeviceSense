using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceSense.Core.Models;
using DeviceSense.Core.Services.Battery;
using DeviceSense.Core.Services.Insights;
using DeviceSense.Core.Services.Network;
using DeviceSense.Core.Services.Performance;
using DeviceSense.Core.Services.Peripherals;
using DeviceSense.Core.Services.Security;
using DeviceSense.Core.Services.Software;
using DeviceSense.Core.Services.Storage;
using DeviceSense.Core.Services.SystemHealth;

namespace DeviceSense.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly CpuMonitorService _cpuService;
    private readonly RamMonitorService _ramService;
    private readonly GpuMonitorService _gpuService;
    private readonly BatteryService _batteryService;
    private readonly StorageScanService _storageService;
    private readonly NetworkMonitorService _networkService;
    private readonly SecurityService _securityService;
    private readonly SystemHealthService _sysHealthService;
    private readonly PeripheralService _peripheralService;
    private readonly SoftwareInventoryService _softwareService;
    private readonly InsightEngine _insightEngine;
    private System.Threading.Timer? _refreshTimer;

    [ObservableProperty] private SystemSnapshot _snapshot = new();
    [ObservableProperty] private bool _isLoading = true;
    [ObservableProperty] private string _currentPage = "Dashboard";
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _isSearchOpen;
    [ObservableProperty] private string _statusText = "System Protected";

    public MainViewModel(
        CpuMonitorService cpuService, RamMonitorService ramService, GpuMonitorService gpuService,
        BatteryService batteryService, StorageScanService storageService,
        NetworkMonitorService networkService, SecurityService securityService,
        SystemHealthService sysHealthService, PeripheralService peripheralService,
        SoftwareInventoryService softwareService, InsightEngine insightEngine)
    {
        _cpuService = cpuService;
        _ramService = ramService;
        _gpuService = gpuService;
        _batteryService = batteryService;
        _storageService = storageService;
        _networkService = networkService;
        _securityService = securityService;
        _sysHealthService = sysHealthService;
        _peripheralService = peripheralService;
        _softwareService = softwareService;
        _insightEngine = insightEngine;
    }

    public async Task InitializeAsync()
    {
        await RefreshDataAsync();
        _refreshTimer = new System.Threading.Timer(async _ =>
        {
            await System.Windows.Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                try { await RefreshDataAsync(); } catch { }
            });
        }, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5));
    }

    [RelayCommand]
    public async Task RefreshDataAsync()
    {
        try
        {
            IsLoading = true;
            var cpuTask = _cpuService.GetInfoAsync();
            var ramTask = _ramService.GetInfoAsync();
            var gpuTask = _gpuService.GetInfoAsync();
            var batteryTask = _batteryService.GetInfoAsync();
            var storageTask = _storageService.GetInfoAsync();
            var networkTask = _networkService.GetInfoAsync();
            var securityTask = _securityService.GetInfoAsync();
            var systemHealthTask = _sysHealthService.GetInfoAsync();
            var peripheralsTask = _peripheralService.GetInfoAsync();
            var softwareTask = _softwareService.GetInfoAsync();

            await Task.WhenAll(cpuTask, ramTask, gpuTask, batteryTask, storageTask, networkTask,
                securityTask, systemHealthTask, peripheralsTask, softwareTask);

            var snap = new SystemSnapshot
            {
                Cpu = cpuTask.Result,
                Ram = ramTask.Result,
                Gpu = gpuTask.Result,
                Battery = batteryTask.Result,
                Storage = storageTask.Result,
                Network = networkTask.Result,
                Security = securityTask.Result,
                SystemHealth = systemHealthTask.Result,
                Peripherals = peripheralsTask.Result,
                Software = softwareTask.Result,
                Uptime = systemHealthTask.Result.Uptime
            };
            snap.Insights = _insightEngine.Analyze(snap);
            Snapshot = snap;
        }
        catch { }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    public void Navigate(string page) => CurrentPage = page;

    [RelayCommand]
    public void ToggleSearch() => IsSearchOpen = !IsSearchOpen;
}
