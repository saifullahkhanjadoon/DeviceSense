using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class BatteryView : UserControl
{
    public BatteryView() { InitializeComponent(); }

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not BatteryViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);
        var bat = snapshot.Battery;
        if (bat == null) return;

        BatteryHealthPct.Text = $"{bat.HealthPercent:F0}%";
        var healthColor = bat.HealthPercent >= 80 ? Color.FromRgb(76, 175, 80) : bat.HealthPercent >= 60 ? Color.FromRgb(255, 152, 0) : Color.FromRgb(244, 67, 54);
        BatteryHealthPct.Foreground = new SolidColorBrush(healthColor);
        BatteryHealthLabel.Text = bat.HealthPercent >= 80 ? "Good" : bat.HealthPercent >= 60 ? "Warning" : "Critical";
        BatteryHealthLabel.Foreground = new SolidColorBrush(healthColor);
        BatteryHealthNote.Text = bat.HealthPercent >= 80
            ? "Battery health is excellent. Keep using the original charger."
            : $"Your battery health is below the ideal range. {bat.EstimatedReplacementNote}.";

        EstTimeText.Text = $"{bat.EstimatedTimeRemaining:hh\\h\\ mm\\m}";
        FullCapText.Text = $"{bat.FullChargeCapacityMWh:N0} mWh";
        DesignCapText.Text = $"{bat.DesignCapacityMWh:N0} mWh";

        // Fill bar proportional to current charge
        var fillWidth = (bat.CurrentChargePercent / 100.0) * 76.0;
        BatteryFillBar.Width = Math.Max(2, fillWidth);

        // Battery info table
        var infos = new List<BatteryInfoRow>
        {
            new("Battery Status", bat.Status, bat.Status == "Discharging" ? "#FF9800" : "#4CAF50"),
            new("Current Charge", $"{bat.CurrentChargePercent:F0}%", "White"),
            new("Current Capacity", $"{bat.FullChargeCapacityMWh:N0} mWh", "White"),
            new("Design Capacity", $"{bat.DesignCapacityMWh:N0} mWh", "White"),
            new("Voltage", $"{bat.VoltageV:F1} V", "White"),
            new("Cycle Count", bat.CycleCount.ToString(), "White"),
            new("Temperature", $"{bat.TemperatureCelsius:F0} °C", "White"),
            new("Manufacture Date", bat.ManufactureDate.ToString("dd MMM yyyy"), "White"),
            new("Battery Type", bat.BatteryType, "White")
        };
        BatInfoPanel.ItemsSource = infos;

        // Usage legend
        UsageLegendPanel.Children.Clear();
        foreach (var cat in bat.UsageBreakdown)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 3) };
            row.Children.Add(new Border { Width = 10, Height = 10, Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.Color)), CornerRadius = new CornerRadius(2), Margin = new Thickness(0, 0, 6, 0) });
            row.Children.Add(new TextBlock { Text = $"{cat.Name}  {cat.Percent:F0}%", FontSize = 11, Foreground = Brushes.White });
            UsageLegendPanel.Children.Add(row);
        }
    }
}

public record BatteryInfoRow(string Key, string Value, string ValueColor);
