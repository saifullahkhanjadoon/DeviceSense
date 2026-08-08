using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Storage;

namespace DeviceSense.UI.ViewModels;

public partial class StorageViewModel : ObservableObject
{
    [ObservableProperty] private StorageInfo? _storage;
    [ObservableProperty] private ISeries[] _breakdownSeries = Array.Empty<ISeries>();

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        Storage = snapshot.Storage;
        if (snapshot.Storage != null) UpdateCharts(snapshot.Storage);
    }

    private void UpdateCharts(StorageInfo info)
    {
        BreakdownSeries = info.Categories.Select(c => (ISeries)new PieSeries<double>
        {
            Values = new[] { c.SizeGB },
            Name = c.Name,
            Fill = new SolidColorPaint(SKColor.Parse(c.Color)),
            Stroke = null,
            InnerRadius = 60,
            OuterRadiusOffset = 4
        }).ToArray();
    }
}
