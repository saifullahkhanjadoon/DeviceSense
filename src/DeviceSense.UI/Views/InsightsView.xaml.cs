using System.Windows.Controls;
using DeviceSense.Core.Models;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class InsightsView : UserControl
{
    public InsightsView() => InitializeComponent();

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (DataContext is not InsightsViewModel vm) return;
        vm.UpdateFromSnapshot(snapshot);
        GoodCountText.Text = vm.GoodCount.ToString();
        WarningCountText.Text = vm.WarningCount.ToString();
        CriticalCountText.Text = vm.CriticalCount.ToString();
        InsightsPanel.ItemsSource = snapshot.Insights;
    }
}
