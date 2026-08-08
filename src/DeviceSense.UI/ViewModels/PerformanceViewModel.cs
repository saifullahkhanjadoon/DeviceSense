using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Performance;

namespace DeviceSense.UI.ViewModels;

public partial class PerformanceViewModel : ObservableObject
{
    [ObservableProperty] private CpuInfo? _cpu;
    [ObservableProperty] private RamInfo? _ram;
    [ObservableProperty] private GpuInfo? _gpu;
    [ObservableProperty] private string _selectedTab = "CPU";
    [ObservableProperty] private ISeries[] _cpuLineSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _ramLineSeries = Array.Empty<ISeries>();
    // BUGFIX: CPU aur RAM chart ke liye ALAG ALAG axis instances honi chahiye.
    // Pehle TimeXAxes/PercentYAxes EK HI object CPU aur RAM dono CartesianChart
    // controls ko diya ja raha tha — LiveCharts mein ek Axis instance do charts
    // ke beech share karna supported nahi hai, isi wajah se tab switch karne par
    // graph blank/stale/galat ho raha tha. Ab har chart ki apni axis hai.
    [ObservableProperty] private Axis[] _cpuXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _cpuYAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _ramXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _ramYAxes = Array.Empty<Axis>();
    [ObservableProperty] private ISeries[] _coreBarSeries = Array.Empty<ISeries>();

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        Cpu = snapshot.Cpu;
        Ram = snapshot.Ram;
        Gpu = snapshot.Gpu;
        if (snapshot.Cpu != null) UpdateCpuCharts(snapshot.Cpu);
        if (snapshot.Ram != null) UpdateRamChart(snapshot.Ram);
    }

    private void UpdateCpuCharts(CpuInfo cpu)
    {
        var yAxis = new Axis { MinLimit = 0, MaxLimit = 100, LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 10, SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#2C3050")) { StrokeThickness = 1 } };
        var xAxis = new Axis { LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 10, ShowSeparatorLines = false,
            Labels = cpu.UsageHistory.Select((_, i) => i % 15 == 0 ? $"{(cpu.UsageHistory.Count - i)}s" : "").ToList() };
        CpuLineSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = cpu.UsageHistory.Select(p => p.UsagePercent).ToList(),
                Stroke = new SolidColorPaint(SKColor.Parse("#4A90E2")) { StrokeThickness = 2 },
                Fill = new LinearGradientPaint(new SKColor(74, 144, 226, 60), new SKColor(74, 144, 226, 0), new SKPoint(0, 0), new SKPoint(0, 1)),
                GeometrySize = 0, LineSmoothness = 0.5
            }
        };
        CpuXAxes = new[] { xAxis };
        CpuYAxes = new[] { yAxis };

        if (cpu.CoreUsages.Any())
        {
            CoreBarSeries = new ISeries[]
            {
                new RowSeries<double>
                {
                    Values = cpu.CoreUsages,
                    Fill = new SolidColorPaint(SKColor.Parse("#4A90E2")),
                    MaxBarWidth = 12,
                    DataLabelsPaint = new SolidColorPaint(SKColor.Parse("#FFFFFF")),
                    DataLabelsSize = 10,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Right
                }
            };
        }
    }

    private void UpdateRamChart(RamInfo ram)
    {
        var yAxis = new Axis { MinLimit = 0, MaxLimit = 100, LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 10, SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#2C3050")) { StrokeThickness = 1 } };
        var xAxis = new Axis { LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 10, ShowSeparatorLines = false,
            Labels = ram.UsageHistory.Select((_, i) => i % 15 == 0 ? $"{(ram.UsageHistory.Count - i)}s" : "").ToList() };

        RamLineSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = ram.UsageHistory.Select(p => p.UsagePercent).ToList(),
                Stroke = new SolidColorPaint(SKColor.Parse("#FF9800")) { StrokeThickness = 2 },
                Fill = new LinearGradientPaint(new SKColor(255, 152, 0, 60), new SKColor(255, 152, 0, 0), new SKPoint(0, 0), new SKPoint(0, 1)),
                GeometrySize = 0, LineSmoothness = 0.5
            }
        };
        RamXAxes = new[] { xAxis };
        RamYAxes = new[] { yAxis };
    }
}
