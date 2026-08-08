using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using DeviceSense.Core.Models;

namespace DeviceSense.UI.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    [ObservableProperty] private ISeries[] _cpuSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _storageSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _cpuXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _cpuYAxes = Array.Empty<Axis>();

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        if (snapshot.Cpu != null)
            UpdateCpuChart(snapshot.Cpu.UsageHistory.Select(p => p.UsagePercent).ToList());
        if (snapshot.Storage != null)
            UpdateStorageChart(snapshot.Storage.Categories);
    }

    private void UpdateCpuChart(List<double> history)
    {
        CpuSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = history,
                Stroke = new SolidColorPaint(SKColor.Parse("#4A90E2")) { StrokeThickness = 2 },
                Fill = new LinearGradientPaint(new SKColor(74, 144, 226, 80), new SKColor(74, 144, 226, 0), new SKPoint(0, 0), new SKPoint(0, 1)),
                GeometrySize = 0,
                LineSmoothness = 0.5
            }
        };
        CpuXAxes = new Axis[] { new Axis { IsVisible = false, ShowSeparatorLines = false } };
        CpuYAxes = new Axis[] { new Axis { MinLimit = 0, MaxLimit = 100, LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 10, ShowSeparatorLines = false } };
    }

    private void UpdateStorageChart(List<DeviceSense.Core.Models.Storage.StorageCategory> categories)
    {
        StorageSeries = categories.Select(c => (ISeries)new PieSeries<double>
        {
            Values = new[] { c.SizeGB },
            Name = c.Name,
            Fill = new SolidColorPaint(SKColor.Parse(c.Color)),
            Stroke = null,
            InnerRadius = 55,
            OuterRadiusOffset = 4
        }).ToArray();
    }
}
