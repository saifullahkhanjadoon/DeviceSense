using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Battery;
using DeviceSense.Core.Models.Performance;
using DeviceSense.Core.Models.Security;
using DeviceSense.Core.Models.Storage;
using DeviceSense.Core.Services.Insights;
using Xunit;

namespace DeviceSense.Tests;

public class InsightEngineTests
{
    [Fact]
    public void Analyze_GeneratesBatteryAndScoreWarnings()
    {
        var snapshot = new SystemSnapshot
        {
            Cpu = new CpuInfo { UsagePercent = 23, Name = "Test CPU" },
            Ram = new RamInfo { UsagePercent = 68, TotalGB = 16, UsedGB = 10.7 },
            Battery = new BatteryInfo { HealthPercent = 62, EstimatedReplacementNote = "plan replacement" },
            Security = new SecurityInfo { DefenderEnabled = true, FirewallEnabled = true },
            Storage = new StorageInfo { TotalGB = 298, FreeGB = 85, UsedGB = 213 }
        };

        var insights = new InsightEngine().Analyze(snapshot);

        Assert.Contains(insights, i => i.Category == "Battery" && i.Severity == InsightSeverity.Warning);
        Assert.True(snapshot.OverallHealthScore is > 0 and <= 100);
    }
}
