using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class StorageView : UserControl
{
    public StorageView() { InitializeComponent(); }

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not StorageViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);
        if (snapshot.Storage == null) return;

        DrivesPanel.ItemsSource = snapshot.Storage.Drives;
        UpdateStorageLegend(snapshot.Storage.Categories);
    }

    private void UpdateStorageLegend(List<DeviceSense.Core.Models.Storage.StorageCategory> categories)
    {
        StorageLegendPanel.Children.Clear();
        foreach (var cat in categories)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 3) };
            row.Children.Add(new Border { Width = 10, Height = 10, Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.Color)), CornerRadius = new CornerRadius(2), Margin = new Thickness(0, 0, 6, 0) });
            row.Children.Add(new TextBlock { Text = $"{cat.Name}  {cat.SizeGB:F1} GB ({cat.Percent:F1}%)", FontSize = 11, Foreground = Brushes.White });
            StorageLegendPanel.Children.Add(row);
        }
    }

    private void CleanNow_Click(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Process.Start("cleanmgr.exe");
    }
}
