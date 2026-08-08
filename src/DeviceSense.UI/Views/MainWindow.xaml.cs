using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using DeviceSense.UI.ViewModels;
using DeviceSense.UI.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace DeviceSense.UI.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly DashboardViewModel _dashVM;
    private readonly PerformanceViewModel _perfVM;
    private readonly BatteryViewModel _batVM;
    private readonly StorageViewModel _storVM;
    private readonly NetworkViewModel _netVM;
    private readonly SecurityViewModel _secVM;
    private readonly SystemHealthViewModel _sysHVM;
    private readonly PeripheralsViewModel _peripheralsVM;
    private readonly SoftwareViewModel _softwareVM;
    private readonly InsightsViewModel _insightsVM;
    private readonly ChatViewModel _chatVM;
    private readonly AdminViewModel _adminVM;
    private DeviceSense.UI.Services.TrayIconManager? _trayIcon;
    private string _currentPage = "Dashboard";
    private Button? _activeNavButton;

    public MainWindow(MainViewModel vm, DashboardViewModel dashVM, PerformanceViewModel perfVM,
        BatteryViewModel batVM, StorageViewModel storVM, NetworkViewModel netVM,
        SecurityViewModel secVM, SystemHealthViewModel sysHVM, PeripheralsViewModel peripheralsVM,
        SoftwareViewModel softwareVM, InsightsViewModel insightsVM, ChatViewModel chatVM,
        AdminViewModel adminVM)
    {
        InitializeComponent();
        _vm = vm; _dashVM = dashVM; _perfVM = perfVM; _batVM = batVM;
        _storVM = storVM; _netVM = netVM; _secVM = secVM; _sysHVM = sysHVM;
        _peripheralsVM = peripheralsVM; _softwareVM = softwareVM; _insightsVM = insightsVM; _chatVM = chatVM;
        _adminVM = adminVM;

        DashboardPage.DataContext = _dashVM;
        PerformancePage.DataContext = _perfVM;
        BatteryPage.DataContext = _batVM;
        StoragePage.DataContext = _storVM;
        NetworkPage.DataContext = _netVM;
        SecurityPage.DataContext = _secVM;
        SystemHealthPage.DataContext = _sysHVM;
        PeripheralsPage.DataContext = _peripheralsVM;
        SoftwarePage.DataContext = _softwareVM;
        InsightsPage.DataContext = _insightsVM;
        AdminPage.DataContext = _adminVM;
        ChatPanel.DataContext = _chatVM;

        Loaded += MainWindow_Loaded;
        SetActiveNav(NavDashboard);
        LoadSavedApiKey();
    }

    private void LoadSavedApiKey()
    {
        try
        {
            var configPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DeviceSense", "appsettings.json");
            if (File.Exists(configPath))
            {
                var json = File.ReadAllText(configPath);
                var doc = System.Text.Json.JsonDocument.Parse(json);
                var key = doc.RootElement.GetProperty("ApiKey").GetString() ?? "";
                var provider = doc.RootElement.GetProperty("Provider").GetString() ?? "gemini";
                if (!string.IsNullOrEmpty(key))
                    _chatVM.Configure(key, provider);
            }
        }
        catch { }
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        LoadingOverlay.Visibility = Visibility.Visible;
        try
        {
            LoadSystemInfo();
            await _vm.InitializeAsync();
            UpdateAllViewModels();
        }
        finally { LoadingOverlay.Visibility = Visibility.Collapsed; }

        _vm.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(MainViewModel.Snapshot))
                UpdateAllViewModels();
        };

        // Wire Agent mode (Admin LAN feature): when this PC's owner enables Agent mode,
        // it should always serve the latest snapshot that MainViewModel is already refreshing.
        var agentHost = App.Services.GetRequiredService<DeviceSense.Core.Services.Admin.AgentHostService>();
        agentHost.SnapshotProvider = () => _vm.Snapshot;

        // Agent Mode now starts automatically — no manual toggle needed. Combined with
        // StartupManager (auto-launch on boot) and the tray icon (keeps running when
        // "closed"), this PC reports live health to any Admin on the LAN without anyone
        // touching it after the first install.
        _adminVM.AutoEnableAgentMode();
        _adminVM.StartAutoRefresh();

        try
        {
            _trayIcon = new DeviceSense.UI.Services.TrayIconManager(this);
            _trayIcon.Initialize();
        }
        catch
        {
            // Tray icon is a convenience feature — if it fails to initialize on some
            // unusual machine config, the app should keep working normally as a regular window.
        }

        if (App.StartedInBackground)
        {
            // Launched by Windows startup, not by the user — stay out of the way in the tray
            // instead of popping the window up at boot.
            Hide();
        }
    }

    private void LoadSystemInfo()
    {
        try
        {
            UserNameText.Text = Environment.UserName;
            OsInfoText.Text = $"Windows {Environment.OSVersion.Version.Major}.{Environment.OSVersion.Version.Minor}";
            var totalRam = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / (1024.0 * 1024.0 * 1024.0);
            RamStatusText.Text = $"{totalRam:F0} GB RAM";
        }
        catch { }
    }

    private void UpdateAllViewModels()
    {
        var snap = _vm.Snapshot;
        DashboardPage.UpdateFromSnapshot(snap);
        PerformancePage.UpdateFromSnapshot(snap);
        BatteryPage.UpdateFromSnapshot(snap);
        StoragePage.UpdateFromSnapshot(snap);
        NetworkPage.UpdateFromSnapshot(snap);
        SecurityPage.UpdateFromSnapshot(snap);
        SystemHealthPage.UpdateFromSnapshot(snap);
        PeripheralsPage.UpdateFromSnapshot(snap);
        SoftwarePage.UpdateFromSnapshot(snap);
        InsightsPage.UpdateFromSnapshot(snap);
        _chatVM.UpdateSnapshot(snap);

        // Update status bar
        if (snap.Cpu != null)
            CpuStatusText.Text = snap.Cpu.Name.Length > 20 ? snap.Cpu.Name[..20] + "..." : snap.Cpu.Name;
        if (snap.Gpu != null)
            GpuStatusText.Text = snap.Gpu.Name.Length > 16 ? snap.Gpu.Name[..16] : snap.Gpu.Name;
        if (snap.Security != null)
        {
            SecurityStatusText.Text = snap.Security.DefenderEnabled ? "System Protected" : "Security Warning";
            SecurityStatusText.Foreground = snap.Security.DefenderEnabled
                ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80))
                : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
        }
    }

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string page)
        {
            NavigateToPage(page);
            SetActiveNav(btn);
        }
    }

    public void NavigateToPage(string page)
    {
        if (_currentPage == page) return;
        var current = GetCurrentPage();
        var next = GetPage(page);
        if (current == null || next == null) return;
        AnimatePageTransition(current, next);
        _currentPage = page;

        // Update active nav button
        Button? navBtn = page switch
        {
            "Dashboard" => NavDashboard, "Performance" => NavPerformance,
            "Storage" => NavStorage, "Battery" => NavBattery, "Network" => NavNetwork,
            "Security" => NavSecurity, "SystemHealth" => NavSystemHealth,
            "Peripherals" => NavPeripherals, "Software" => NavSoftware,
            "Insights" => NavInsights, "AIAdvisor" => NavAIAdvisor, "Admin" => NavAdmin, _ => null
        };
        if (navBtn != null) SetActiveNav(navBtn);
    }

    private void AnimatePageTransition(UIElement leaving, UIElement entering)
    {
        var fadeOut = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromMilliseconds(140)));
        var slideIn = new ThicknessAnimation(new Thickness(20, 0, 0, 0), new Thickness(0), new Duration(TimeSpan.FromMilliseconds(200)));
        slideIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
        fadeOut.Completed += (_, _) =>
        {
            leaving.Visibility = Visibility.Collapsed;
            leaving.Opacity = 1;
            entering.Visibility = Visibility.Visible;
            var fadeIn = new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(200)));
            entering.BeginAnimation(OpacityProperty, fadeIn);
            if (entering is FrameworkElement fe)
                fe.BeginAnimation(MarginProperty, slideIn);
        };
        leaving.BeginAnimation(OpacityProperty, fadeOut);
    }

    private UIElement? GetCurrentPage() => _currentPage switch
    {
        "Dashboard" => DashboardPage, "Performance" => PerformancePage,
        "Storage" => StoragePage, "Battery" => BatteryPage, "Network" => NetworkPage,
        "Security" => SecurityPage, "SystemHealth" => SystemHealthPage,
        "Peripherals" => PeripheralsPage, "Software" => SoftwarePage,
        "Insights" => InsightsPage, "Settings" => SettingsPage,
        "Admin" => AdminPage,
        "AIAdvisor" => DashboardPage, _ => DashboardPage
    };

    private UIElement? GetPage(string page) => page switch
    {
        "Dashboard" => DashboardPage, "Performance" => PerformancePage,
        "Storage" => StoragePage, "Battery" => BatteryPage, "Network" => NetworkPage,
        "Security" => SecurityPage, "SystemHealth" => SystemHealthPage,
        "Peripherals" => PeripheralsPage, "Software" => SoftwarePage,
        "Insights" => InsightsPage, "Settings" => SettingsPage,
        "Admin" => AdminPage,
        "AIAdvisor" => DashboardPage, _ => DashboardPage
    };

    private void SetActiveNav(Button btn)
    {
        ClearActiveNav();
        _activeNavButton = btn;
        btn.Background = new System.Windows.Media.SolidColorBrush(
            System.Windows.Media.Color.FromRgb(30, 34, 53));
        foreach (TextBlock tb in FindVisualChildren<TextBlock>(btn))
            tb.Foreground = System.Windows.Media.Brushes.White;
        foreach (MaterialIcon icon in FindVisualChildren<MaterialIcon>(btn))
            icon.Fill = System.Windows.Media.Brushes.White;
    }

    private void ClearActiveNav()
    {
        if (_activeNavButton == null) return;
        _activeNavButton.Background = System.Windows.Media.Brushes.Transparent;
        var muted = (System.Windows.Media.Brush)FindResource("TextSecondaryBrush");
        foreach (TextBlock tb in FindVisualChildren<TextBlock>(_activeNavButton))
            tb.Foreground = muted;
        foreach (MaterialIcon icon in FindVisualChildren<MaterialIcon>(_activeNavButton))
            icon.Fill = muted;
        _activeNavButton = null;
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        int count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent);
        for (int i = 0; i < count; i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is T t) yield return t;
            foreach (var sub in FindVisualChildren<T>(child)) yield return sub;
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2) MaximizeButton_Click(sender, e);
        else { try { DragMove(); } catch { } }
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    private void ThemeToggle_Click(object sender, RoutedEventArgs e) { }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        NavigateToPage("Settings");
        ClearActiveNav();
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        await _vm.RefreshDataAsync();
    }

    private void UpdateBtn_Click(object sender, RoutedEventArgs e)
    {
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("ms-settings:windowsupdate") { UseShellExecute = true }); }
        catch { }
    }

    private void ExportReport_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new Microsoft.Win32.SaveFileDialog
        {
            FileName = $"DeviceSense_Report_{DateTime.Now:yyyyMMdd_HHmm}.txt",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
        };
        if (dlg.ShowDialog() == true)
        {
            try
            {
                var snap = _vm.Snapshot;
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("=== DEVICE SENSE HEALTH REPORT ===");
                sb.AppendLine($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}");
                sb.AppendLine($"Overall Score: {snap.OverallHealthScore}/100");
                sb.AppendLine();
                if (snap.Cpu != null) sb.AppendLine($"CPU: {snap.Cpu.Name} — {snap.Cpu.UsagePercent}% usage, {snap.Cpu.TemperatureCelsius}°C");
                if (snap.Ram != null) sb.AppendLine($"RAM: {snap.Ram.UsedGB:F1} / {snap.Ram.TotalGB:F1} GB ({snap.Ram.UsagePercent:F0}%)");
                if (snap.Battery != null) sb.AppendLine($"Battery: {snap.Battery.HealthPercent}% health, {snap.Battery.CycleCount} cycles");
                if (snap.Storage != null) sb.AppendLine($"Storage: {snap.Storage.UsedGB:F0} / {snap.Storage.TotalGB:F0} GB used");
                sb.AppendLine();
                sb.AppendLine("=== INSIGHTS ===");
                foreach (var ins in snap.Insights)
                    sb.AppendLine($"[{ins.Severity}] {ins.Title}: {ins.Message}");
                File.WriteAllText(dlg.FileName, sb.ToString());
                MessageBox.Show($"Report saved to:\n{dlg.FileName}", "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox tb && tb.Text == "Search anything...")
        {
            tb.Text = "";
            tb.Foreground = System.Windows.Media.Brushes.White;
        }
    }

    private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox tb && string.IsNullOrEmpty(tb.Text))
        {
            tb.Text = "Search anything...";
            tb.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(139, 156, 200));
        }
    }
}
