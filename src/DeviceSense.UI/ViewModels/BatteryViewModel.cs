using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Battery;

namespace DeviceSense.UI.ViewModels;

public partial class BatteryViewModel : ObservableObject
{
    [ObservableProperty] private BatteryInfo? _battery;
    [ObservableProperty] private ISeries[] _levelSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _healthSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _usageSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _levelXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _levelYAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _healthXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _healthYAxes = Array.Empty<Axis>();
    [ObservableProperty] private string _healthLabel = "Good";
    [ObservableProperty] private string _healthColor = "#4CAF50";

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        Battery = snapshot.Battery;
        if (snapshot.Battery != null) UpdateCharts(snapshot.Battery);
    }

    private void UpdateCharts(BatteryInfo bat)
    {
        HealthLabel = bat.HealthPercent >= 80 ? "Good" : bat.HealthPercent >= 60 ? "Warning" : "Critical";
        HealthColor = bat.HealthPercent >= 80 ? "#4CAF50" : bat.HealthPercent >= 60 ? "#FF9800" : "#F44336";

        LevelSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = bat.LevelHistory.Select(p => p.LevelPercent).ToList(),
                Stroke = new SolidColorPaint(SKColor.Parse("#4CAF50")) { StrokeThickness = 2 },
                Fill = new LinearGradientPaint(new SKColor(76, 175, 80, 60), new SKColor(76, 175, 80, 0), new SKPoint(0, 0), new SKPoint(0, 1)),
                GeometrySize = 0, LineSmoothness = 0.4
            }
        };
        LevelXAxes = new[] { new Axis { IsVisible = false, ShowSeparatorLines = false } };
        LevelYAxes = new[] { new Axis { MinLimit = 0, MaxLimit = 100, LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 10, SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#2C3050")) { StrokeThickness = 1 } } };

        HealthSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = bat.HealthHistory.Select(p => p.HealthPercent).ToList(),
                Stroke = new SolidColorPaint(SKColor.Parse(HealthColor)) { StrokeThickness = 2 },
                Fill = new LinearGradientPaint(new SKColor(255, 152, 0, 60), new SKColor(255, 152, 0, 0), new SKPoint(0, 0), new SKPoint(0, 1)),
                GeometrySize = 4, LineSmoothness = 0.6
            }
        };

        HealthXAxes = new[] { new Axis { Labels = bat.HealthHistory.Select((p, i) => i % 4 == 0 ? p.Date.ToString("MMM yy") : "").ToList(), LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 9, ShowSeparatorLines = false } };
        HealthYAxes = new[] { new Axis { MinLimit = 50, MaxLimit = 100, LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 10, SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#2C3050")) { StrokeThickness = 1 } } };

        UsageSeries = bat.UsageBreakdown.Select(u => (ISeries)new PieSeries<double>
        {
            Values = new[] { u.Percent },
            Name = u.Name,
            Fill = new SolidColorPaint(SKColor.Parse(u.Color)),
            Stroke = null,
            InnerRadius = 45,
            OuterRadiusOffset = 4
        }).ToArray();
    }
}
