using CommunityToolkit.Mvvm.ComponentModel;
using DeviceSense.Core.Models;

namespace DeviceSense.UI.ViewModels;

public partial class InsightsViewModel : ObservableObject
{
    [ObservableProperty] private IReadOnlyList<Insight> _insights = Array.Empty<Insight>();
    [ObservableProperty] private int _goodCount;
    [ObservableProperty] private int _warningCount;
    [ObservableProperty] private int _criticalCount;

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        Insights = snapshot.Insights;
        GoodCount = snapshot.Insights.Count(i => i.Severity == InsightSeverity.Good);
        WarningCount = snapshot.Insights.Count(i => i.Severity == InsightSeverity.Warning);
        CriticalCount = snapshot.Insights.Count(i => i.Severity == InsightSeverity.Critical);
    }
}
