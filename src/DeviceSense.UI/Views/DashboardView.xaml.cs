using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Performance;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is DashboardViewModel vm)
            vm.PropertyChanged += (_, args) => { if (args.PropertyName == nameof(DashboardViewModel.CpuSeries)) UpdateUI(); };
    }

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        try
        {
            if (DataContext is DashboardViewModel vm) vm.UpdateFromSnapshot(snapshot);
            if (snapshot.Cpu != null)
            {
                CpuUsageText.Text = snapshot.Cpu.UsagePercent.ToString("F0");
                CpuTempText.Text = $"Temp: {snapshot.Cpu.TemperatureCelsius:F0}°C";
                CpuStatusLabel.Text = snapshot.Cpu.UsagePercent > 80 ? "High" : snapshot.Cpu.UsagePercent > 60 ? "Moderate" : "Good";
                CpuStatusLabel.Foreground = snapshot.Cpu.UsagePercent > 80 ? Brushes.Red : snapshot.Cpu.UsagePercent > 60 ? Brushes.Orange : new SolidColorBrush(Color.FromRgb(76, 175, 80));
                CpuRealtimeLabel.Text = $"{snapshot.Cpu.UsagePercent:F0}%";
                TopAppsPanel.ItemsSource = snapshot.Cpu.TopProcesses;
            }
            if (snapshot.Ram != null)
            {
                RamUsageText.Text = snapshot.Ram.UsagePercent.ToString("F0");
                RamDetailText.Text = $"{snapshot.Ram.UsedGB:F1} GB / {snapshot.Ram.TotalGB:F1} GB";
                RamStatusLabel.Text = snapshot.Ram.UsagePercent > 80 ? "High" : snapshot.Ram.UsagePercent > 60 ? "Moderate" : "Good";
                RamStatusLabel.Foreground = snapshot.Ram.UsagePercent > 80 ? Brushes.Red : snapshot.Ram.UsagePercent > 60 ? new SolidColorBrush(Color.FromRgb(255, 152, 0)) : new SolidColorBrush(Color.FromRgb(76, 175, 80));
            }
            if (snapshot.Storage != null)
            {
                var usedPct = snapshot.Storage.TotalGB > 0 ? (snapshot.Storage.UsedGB / snapshot.Storage.TotalGB) * 100 : 0;
                StorageUsageText.Text = usedPct.ToString("F0");
                StorageDetailText.Text = $"{snapshot.Storage.UsedGB:F0} GB / {snapshot.Storage.TotalGB:F0} GB";
                StorageStatusLabel.Text = usedPct > 90 ? "Critical" : usedPct > 75 ? "Warning" : "Good";
                StorageStatusLabel.Foreground = usedPct > 90 ? Brushes.Red : usedPct > 75 ? new SolidColorBrush(Color.FromRgb(255, 152, 0)) : new SolidColorBrush(Color.FromRgb(76, 175, 80));
                UpdateStorageLegend(snapshot.Storage.Categories);
            }
            if (snapshot.Battery != null)
            {
                BatteryHealthText.Text = snapshot.Battery.HealthPercent.ToString("F0");
                BatteryTimeText.Text = $"{snapshot.Battery.EstimatedTimeRemaining:hh\\h\\ mm\\m} Est. remaining";
                BatteryStatusLabel.Text = snapshot.Battery.HealthPercent >= 80 ? "Good" : snapshot.Battery.HealthPercent >= 60 ? "Warning" : "Critical";
                BatteryStatusLabel.Foreground = snapshot.Battery.HealthPercent >= 80 ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : snapshot.Battery.HealthPercent >= 60 ? new SolidColorBrush(Color.FromRgb(255, 152, 0)) : Brushes.Red;
            }
            if (snapshot.Network != null)
            {
                DownloadText.Text = snapshot.Network.DownloadMbps.ToString("F1");
                UploadText.Text = snapshot.Network.UploadMbps.ToString("F1");
                PingText.Text = $"Ping: {snapshot.Network.PingMs:F0} ms";
                WifiSignalText.Text = $"{snapshot.Network.WifiSignalPercent:F0}%";
                WifiQualityText.Text = snapshot.Network.WifiQuality;
                WifiDbmText.Text = $"{snapshot.Network.WifiSignalDbm:F0} dBm";
                WifiSsidText.Text = $"Connected to: {snapshot.Network.WifiSsid}";
            }
            UptimeText.Text = $"{(int)snapshot.Uptime.TotalDays}d {snapshot.Uptime.Hours}h {snapshot.Uptime.Minutes}m";
            HealthScoreText.Text = snapshot.OverallHealthScore.ToString("F0");
            HealthScoreLabel.Text = snapshot.OverallHealthScore >= 80 ? "Good" : snapshot.OverallHealthScore >= 60 ? "Fair" : "Poor";
            HealthScoreLabel.Foreground = snapshot.OverallHealthScore >= 80 ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : snapshot.OverallHealthScore >= 60 ? new SolidColorBrush(Color.FromRgb(255, 152, 0)) : Brushes.Red;

            UpdateInsightCards(snapshot.Insights);
        }
        catch { }
    }

    private void UpdateUI() { }

    private void UpdateStorageLegend(List<DeviceSense.Core.Models.Storage.StorageCategory> categories)
    {
        StorageLegendPanel.Children.Clear();
        foreach (var cat in categories)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
            row.Children.Add(new Border { Width = 10, Height = 10, Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.Color)), CornerRadius = new CornerRadius(2), Margin = new Thickness(0, 0, 6, 0) });
            var label = new TextBlock { FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(139, 156, 200)) };
            label.Inlines.Add(new System.Windows.Documents.Run($"{cat.Name}") { FontWeight = FontWeights.Normal });
            label.Inlines.Add(new System.Windows.Documents.Run($"  {cat.SizeGB:F1} GB ({cat.Percent:F1}%)") { Foreground = Brushes.White });
            row.Children.Add(label);
            StorageLegendPanel.Children.Add(row);
        }
        var total = categories.Sum(c => c.SizeGB);
        var totalRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 0) };
        totalRow.Children.Add(new TextBlock { Text = $"Total: {total:F0} GB", FontSize = 11, Foreground = Brushes.White, FontWeight = FontWeights.SemiBold });
        StorageLegendPanel.Children.Add(totalRow);
    }

    private void UpdateInsightCards(List<Insight> insights)
    {
        InsightsGrid.Children.Clear();
        foreach (var insight in insights.Take(4))
        {
            var card = CreateInsightCard(insight);
            InsightsGrid.Children.Add(card);
        }
    }

    private static Border CreateInsightCard(Insight insight)
    {
        var color = insight.Severity switch
        {
            InsightSeverity.Good => Color.FromRgb(76, 175, 80),
            InsightSeverity.Warning => Color.FromRgb(255, 152, 0),
            _ => Color.FromRgb(244, 67, 54)
        };
        var icon = insight.Severity switch { InsightSeverity.Good => "OK", InsightSeverity.Warning => "WARN", _ => "CRITICAL" };
        var severityText = insight.Severity.ToString();

        var card = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(26, 29, 39)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(80, color.R, color.G, color.B)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14),
            Margin = new Thickness(3),
            Cursor = Cursors.Hand
        };

        var sp = new StackPanel();
        var header = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
        header.Children.Add(new TextBlock { Text = icon, FontSize = 13, Margin = new Thickness(0, 0, 6, 0) });
        header.Children.Add(new TextBlock { Text = insight.Title, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White });
        sp.Children.Add(header);
        sp.Children.Add(new TextBlock { Text = severityText, FontSize = 11, Foreground = new SolidColorBrush(color), FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 6) });
        sp.Children.Add(new TextBlock { Text = insight.Message, FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(139, 156, 200)), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) });

        if (!string.IsNullOrEmpty(insight.ActionLabel))
        {
            var btn = new Button
            {
                Content = insight.ActionLabel,
                Style = (Style)Application.Current.FindResource("PrimaryButtonStyle"),
                FontSize = 11, Height = 28
            };
            sp.Children.Add(btn);
        }

        card.Child = sp;
        return card;
    }

    private void CpuCard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (Window.GetWindow(this) is MainWindow mw) mw.NavigateToPage("Performance");
    }
    private void StorageCard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (Window.GetWindow(this) is MainWindow mw) mw.NavigateToPage("Storage");
    }
    private void BatteryCard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (Window.GetWindow(this) is MainWindow mw) mw.NavigateToPage("Battery");
    }
}
