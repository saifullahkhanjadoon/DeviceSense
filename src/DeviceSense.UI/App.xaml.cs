using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using DeviceSense.AI;
using DeviceSense.Core.Services.Battery;
using DeviceSense.Core.Services.Insights;
using DeviceSense.Core.Services.Network;
using DeviceSense.Core.Services.Performance;
using DeviceSense.Core.Services.Peripherals;
using DeviceSense.Core.Services.Software;
using DeviceSense.Core.Services.Security;
using DeviceSense.Core.Services.Storage;
using DeviceSense.Core.Services.SystemHealth;
using DeviceSense.Core.Services.Admin;
using DeviceSense.Data.Repositories;
using DeviceSense.UI.ViewModels;
using DeviceSense.UI.Views;
using DeviceSense.UI.Services;

namespace DeviceSense.UI;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;
    public static bool StartedInBackground { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        StartedInBackground = e.Args.Contains("--background");

        // Safety net: without this, an unhandled exception anywhere (e.g. in a background
        // timer or async void handler) silently kills the whole process — which looked like
        // "the app flashes and disappears" with no error shown. Now it shows a message box
        // and keeps running where possible, instead of vanishing.
        DispatcherUnhandledException += (_, args) =>
        {
            System.Windows.MessageBox.Show(
                $"DeviceSense hit an unexpected error and recovered:\n\n{args.Exception.Message}",
                "DeviceSense", MessageBoxButton.OK, MessageBoxImage.Warning);
            args.Handled = true;
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            System.Windows.MessageBox.Show(
                $"DeviceSense hit a critical error:\n\n{(args.ExceptionObject as Exception)?.Message}",
                "DeviceSense", MessageBoxButton.OK, MessageBoxImage.Error);
        };

        // Register DeviceSense to auto-launch on Windows login, so Agent Mode can come online
        // by itself on every boot without anyone opening the app manually. Safe to call every
        // launch — it just (re)writes the same registry value.
        StartupManager.EnableStartup();

        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();
        var window = Services.GetRequiredService<MainWindow>();
        window.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<CpuMonitorService>();
        services.AddSingleton<RamMonitorService>();
        services.AddSingleton<GpuMonitorService>();
        services.AddSingleton<BatteryService>();
        services.AddSingleton<StorageScanService>();
        services.AddSingleton<NetworkMonitorService>();
        services.AddSingleton<SecurityService>();
        services.AddSingleton<SystemHealthService>();
        services.AddSingleton<PeripheralService>();
        services.AddSingleton<SoftwareInventoryService>();
        services.AddSingleton<InsightEngine>();
        services.AddSingleton<AiClient>();
        services.AddSingleton<PromptBuilder>();
        services.AddSingleton<ChatService>();
        services.AddSingleton<HealthHistoryRepository>();
        services.AddSingleton<AgentHostService>();
        services.AddSingleton<AdminMonitorService>();
        services.AddSingleton<AdminViewModel>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<DashboardViewModel>();
        services.AddSingleton<PerformanceViewModel>();
        services.AddSingleton<BatteryViewModel>();
        services.AddSingleton<StorageViewModel>();
        services.AddSingleton<NetworkViewModel>();
        services.AddSingleton<SecurityViewModel>();
        services.AddSingleton<SystemHealthViewModel>();
        services.AddSingleton<PeripheralsViewModel>();
        services.AddSingleton<SoftwareViewModel>();
        services.AddSingleton<InsightsViewModel>();
        services.AddSingleton<ChatViewModel>();
        services.AddSingleton<MainWindow>();
    }
}
