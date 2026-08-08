using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Network;

namespace DeviceSense.UI.ViewModels;

public partial class NetworkViewModel : ObservableObject
{
    [ObservableProperty] private NetworkInfo? _network;
    [ObservableProperty] private ISeries[] _downloadSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _uploadSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _netXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _netYAxes = Array.Empty<Axis>();

    public void UpdateFromSnapshot(SystemSnapshot snapshot)
    {
        Network = snapshot.Network;
        if (snapshot.Network != null) UpdateCharts(snapshot.Network);
    }

    private void UpdateCharts(NetworkInfo net)
    {
        var history = net.SpeedHistory;
        DownloadSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = history.Select(p => p.DownloadMbps).ToList(),
                Stroke = new SolidColorPaint(SKColor.Parse("#4CAF50")) { StrokeThickness = 2 },
                Fill = new LinearGradientPaint(new SKColor(76, 175, 80, 50), new SKColor(76, 175, 80, 0), new SKPoint(0, 0), new SKPoint(0, 1)),
                GeometrySize = 0, LineSmoothness = 0.5, Name = "Download"
            }
        };
        UploadSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = history.Select(p => p.UploadMbps).ToList(),
                Stroke = new SolidColorPaint(SKColor.Parse("#4A90E2")) { StrokeThickness = 2 },
                Fill = new LinearGradientPaint(new SKColor(74, 144, 226, 50), new SKColor(74, 144, 226, 0), new SKPoint(0, 0), new SKPoint(0, 1)),
                GeometrySize = 0, LineSmoothness = 0.5, Name = "Upload"
            }
        };
        NetXAxes = new[] { new Axis { IsVisible = false, ShowSeparatorLines = false } };
        NetYAxes = new[] { new Axis { MinLimit = 0, LabelsPaint = new SolidColorPaint(SKColor.Parse("#8B9CC8")), TextSize = 10, SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#2C3050")) { StrokeThickness = 1 } } };
    }
}
