using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class PerformanceView : UserControl
{
    private Button? _activeTabButton;

    public PerformanceView()
    {
        InitializeComponent();
        SetActiveTab(TabCpu);
    }

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not PerformanceViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);

        UpdateCpuTab(snapshot);
        UpdateGpuTab(snapshot);
        UpdateRamTab(snapshot);
        UpdateSensorsTab(snapshot);
        UpdateDiskIOTab(snapshot);
        UpdateFanTab(snapshot);
    }

    private void UpdateCpuTab(SystemSnapshot snapshot)
    {
        var cpu = snapshot.Cpu;
        if (cpu == null) return;

        CpuCurrentPct.Text = $"{cpu.UsagePercent:F0}%";
        CpuNameText.Text = cpu.Name;
        CpuGenText.Text = $"@ {cpu.BaseSpeedGHz:F2} GHz";
        CpuCoresText.Text = cpu.Cores.ToString();
        CpuThreadsText.Text = cpu.Threads.ToString();
        CpuBaseSpeedText.Text = $"{cpu.BaseSpeedGHz:F2} GHz";
        CpuMaxSpeedText.Text = $"{cpu.MaxSpeedGHz:F2} GHz";
        CpuSocketText.Text = string.IsNullOrWhiteSpace(cpu.Socket) ? "N/A" : cpu.Socket;
        CpuTechnologyText.Text = string.IsNullOrWhiteSpace(cpu.Technology) ? "N/A" : cpu.Technology;
        CpuTdpText.Text = cpu.TdpWatts > 0 ? $"{cpu.TdpWatts:F0} W" : "N/A";
        TempBigText.Text = $"{cpu.TemperatureCelsius:F0} °C";
        var tempColor = cpu.TemperatureCelsius > 85 ? Color.FromRgb(244, 67, 54) : cpu.TemperatureCelsius > 70 ? Color.FromRgb(255, 152, 0) : Color.FromRgb(76, 175, 80);
        TempBigText.Foreground = new SolidColorBrush(tempColor);
        TempStatusText.Text = cpu.TemperatureCelsius > 85 ? "Critical" : cpu.TemperatureCelsius > 70 ? "Warm" : "Normal";
        TempStatusText.Foreground = new SolidColorBrush(tempColor);
        TempMinText.Text = $"{cpu.TemperatureCelsius - 4:F0} °C";
        TempMaxText.Text = $"{cpu.TemperatureCelsius + 18:F0} °C";

        CoresPanel.Children.Clear();
        for (int i = 0; i < cpu.CoreUsages.Count; i++)
        {
            var usage = cpu.CoreUsages[i];
            var row = new Grid { Margin = new Thickness(0, 3, 0, 3) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(50) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(40) });
            var label = new TextBlock { Text = $"Core {i + 1}", FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(139, 156, 200)), VerticalAlignment = VerticalAlignment.Center };
            var bar = new ProgressBar { Value = usage, Maximum = 100, Height = 5, Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 226)), Background = new SolidColorBrush(Color.FromRgb(44, 48, 80)), Margin = new Thickness(4, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center };
            var pct = new TextBlock { Text = $"{usage:F0}%", FontSize = 11, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(label, 0); Grid.SetColumn(bar, 1); Grid.SetColumn(pct, 2);
            row.Children.Add(label); row.Children.Add(bar); row.Children.Add(pct);
            CoresPanel.Children.Add(row);
        }
        if (cpu.CoreUsages.Any())
        {
            var avgRow = new Grid { Margin = new Thickness(0, 3, 0, 0) };
            avgRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(50) });
            avgRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            avgRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(40) });
            var avg = cpu.CoreUsages.Average();
            avgRow.Children.Add(new TextBlock { Text = "Average", FontSize = 11, Foreground = Brushes.White, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center });
            var bar = new ProgressBar { Value = avg, Maximum = 100, Height = 5, Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 226)), Background = new SolidColorBrush(Color.FromRgb(44, 48, 80)), Margin = new Thickness(4, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(bar, 1);
            avgRow.Children.Add(bar);
            var pct = new TextBlock { Text = $"{avg:F0}%", FontSize = 11, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(pct, 2); avgRow.Children.Add(pct);
            CoresPanel.Children.Add(avgRow);
        }

        ProcessesPanel.ItemsSource = cpu.TopProcesses;
        PerfInsightTime.Text = DateTime.Now.ToString("HH:mm tt");

        var cpuInsight = snapshot.Insights.FirstOrDefault(i => i.Category == "CPU");
        if (cpuInsight != null)
        {
            PerfInsightIcon.Text = cpuInsight.Severity == InsightSeverity.Good ? "OK" : cpuInsight.Severity == InsightSeverity.Warning ? "WARN" : "CRITICAL";
            PerfInsightSeverity.Text = cpuInsight.Severity.ToString();
            PerfInsightSeverity.Foreground = cpuInsight.Severity == InsightSeverity.Good ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : cpuInsight.Severity == InsightSeverity.Warning ? new SolidColorBrush(Color.FromRgb(255, 152, 0)) : Brushes.Red;
            PerfInsightMsg.Text = cpuInsight.Message;
        }
    }

    private void UpdateGpuTab(SystemSnapshot snapshot)
    {
        var gpu = snapshot.Gpu;
        if (gpu == null) return;

        GpuUsageBigText.Text = $"{gpu.UsagePercent:F0} %";
        GpuUsageBar.Value = gpu.UsagePercent;
        GpuVramText.Text = $"{gpu.MemoryUsedMB:F0} / {gpu.MemoryTotalMB:F0} MB";
        GpuPowerText.Text = $"{gpu.PowerWatts:F0} W";
        GpuNameText.Text = string.IsNullOrWhiteSpace(gpu.Name) ? "GPU" : gpu.Name;
        GpuTempSubText.Text = $"{gpu.TemperatureCelsius:F0} °C";
        GpuCoreClockText.Text = $"{gpu.CoreClockMHz:F0} MHz";
        GpuMemClockText.Text = $"{gpu.MemoryClockMHz:F0} MHz";
        GpuFanText.Text = $"{gpu.FanSpeedPercent:F0} %";

        var gpuInsight = snapshot.Insights.FirstOrDefault(i => i.Category == "GPU");
        if (gpuInsight != null)
        {
            GpuInsightIcon.Text = gpuInsight.Severity == InsightSeverity.Good ? "OK" : gpuInsight.Severity == InsightSeverity.Warning ? "WARN" : "CRITICAL";
            GpuInsightSeverity.Text = gpuInsight.Severity.ToString();
            var color = gpuInsight.Severity == InsightSeverity.Good ? Color.FromRgb(76, 175, 80) : gpuInsight.Severity == InsightSeverity.Warning ? Color.FromRgb(255, 152, 0) : Color.FromRgb(244, 67, 54);
            GpuInsightSeverity.Foreground = new SolidColorBrush(color);
            GpuInsightMsg.Text = gpuInsight.Message;
        }
        else
        {
            var severity = gpu.TemperatureCelsius > 85 || gpu.UsagePercent > 90 ? InsightSeverity.Critical
                : gpu.TemperatureCelsius > 75 || gpu.UsagePercent > 80 ? InsightSeverity.Warning : InsightSeverity.Good;
            GpuInsightIcon.Text = severity == InsightSeverity.Good ? "OK" : severity == InsightSeverity.Warning ? "WARN" : "CRITICAL";
            GpuInsightSeverity.Text = severity.ToString();
            var color = severity == InsightSeverity.Good ? Color.FromRgb(76, 175, 80) : severity == InsightSeverity.Warning ? Color.FromRgb(255, 152, 0) : Color.FromRgb(244, 67, 54);
            GpuInsightSeverity.Foreground = new SolidColorBrush(color);
            GpuInsightMsg.Text = severity == InsightSeverity.Good
                ? "GPU usage and temperature are in the normal range."
                : $"GPU usage is at {gpu.UsagePercent:F0}% and temperature is {gpu.TemperatureCelsius:F0}°C. Keep an eye on background GPU load.";
        }
    }

    private void UpdateRamTab(SystemSnapshot snapshot)
    {
        var ram = snapshot.Ram;
        if (ram == null) return;

        RamCurrentPct.Text = $"{ram.UsagePercent:F0}%";
        RamTotalSubText.Text = $"{ram.TotalGB:F1} GB Total";
        RamUsedText.Text = $"{ram.UsedGB:F1} GB";
        RamAvailableText.Text = $"{ram.AvailableGB:F1} GB";
        RamTotalText.Text = $"{ram.TotalGB:F1} GB";
        RamProcessesPanel.ItemsSource = ram.TopProcesses.OrderByDescending(p => p.RamMB).Take(6).ToList();
    }

    private void UpdateSensorsTab(SystemSnapshot snapshot)
    {
        if (snapshot.Cpu != null)
            SensorCpuTempText.Text = $"{snapshot.Cpu.TemperatureCelsius:F0} °C";

        if (snapshot.Gpu != null)
        {
            SensorGpuTempText.Text = $"{snapshot.Gpu.TemperatureCelsius:F0} °C";
            SensorGpuFanText.Text = $"{snapshot.Gpu.FanSpeedPercent:F0} %";
            SensorGpuPowerText.Text = $"{snapshot.Gpu.PowerWatts:F0} W";
        }
    }

    private void UpdateDiskIOTab(SystemSnapshot snapshot)
    {
        var storage = snapshot.Storage;
        DiskIOList.Children.Clear();

        if (storage == null || !storage.Drives.Any())
        {
            DiskIOList.Children.Add(new TextBlock
            {
                Text = "No drive activity data available yet.",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(139, 156, 200))
            });
            return;
        }

        foreach (var drive in storage.Drives)
        {
            var row = new Grid { Margin = new Thickness(0, 6, 0, 6) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var label = new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(drive.Letter) ? "Drive" : drive.Letter,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            };
            var speeds = new TextBlock
            {
                Text = $"Read {drive.ReadSpeedMBps:F1} MB/s   •   Write {drive.WriteSpeedMBps:F1} MB/s",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(139, 156, 200)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(label, 0);
            Grid.SetColumn(speeds, 1);
            row.Children.Add(label);
            row.Children.Add(speeds);
            DiskIOList.Children.Add(row);
        }
    }

    private void UpdateFanTab(SystemSnapshot snapshot)
    {
        if (snapshot.Gpu == null) return;
        FanSpeedBigText.Text = $"{snapshot.Gpu.FanSpeedPercent:F0} %";
        FanSpeedBar.Value = snapshot.Gpu.FanSpeedPercent;
    }

    private void Tab_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn) return;
        SetActiveTab(btn);

        var tag = btn.Tag?.ToString() ?? "CPU";
        CpuPanel.Visibility = tag == "CPU" ? Visibility.Visible : Visibility.Collapsed;
        GpuPanel.Visibility = tag == "GPU" ? Visibility.Visible : Visibility.Collapsed;
        RamPanel.Visibility = tag == "RAM" ? Visibility.Visible : Visibility.Collapsed;
        SensorsPanel.Visibility = tag == "Sensors" ? Visibility.Visible : Visibility.Collapsed;
        DiskIOPanel.Visibility = tag == "DiskIO" ? Visibility.Visible : Visibility.Collapsed;
        FanPanel.Visibility = tag == "Fan" ? Visibility.Visible : Visibility.Collapsed;

        if (DataContext is PerformanceViewModel vm) vm.SelectedTab = tag;
    }

    private void SetActiveTab(Button btn)
    {
        var inactiveBrush = (Brush)FindResource("TextSecondaryBrush");
        var inactiveBorder = (Brush)FindResource("BorderBrush");
        foreach (var b in new[] { TabCpu, TabGpu, TabRam, TabSensors, TabDiskIO, TabFan })
        {
            b.Foreground = inactiveBrush;
            b.BorderBrush = inactiveBorder;
        }
        btn.Foreground = Brushes.White;
        btn.BorderBrush = new SolidColorBrush(Color.FromRgb(74, 144, 226));
        _activeTabButton = btn;
    }
}
