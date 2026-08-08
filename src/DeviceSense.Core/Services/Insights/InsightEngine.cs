using DeviceSense.Core.Models;
using DeviceSense.Core.Services.Insights.Rules;

namespace DeviceSense.Core.Services.Insights;

public class InsightEngine
{
    private readonly List<IInsightRule> _rules;

    public InsightEngine()
    {
        _rules = new List<IInsightRule>
        {
            new BatteryInsightRule(),
            new StartupInsightRule(),
            new StorageInsightRule(),
            new NetworkInsightRule(),
            new SecurityInsightRule(),
            new DiskHealthInsightRule(),
            new RamInsightRule(),
            new CpuInsightRule(),
            new PeripheralInsightRule(),
            new SoftwareInsightRule()
        };
    }

    public List<Insight> Analyze(SystemSnapshot snapshot)
    {
        var insights = new List<Insight>();
        foreach (var rule in _rules)
        {
            try
            {
                var insight = rule.Evaluate(snapshot);
                if (insight != null) insights.Add(insight);
            }
            catch { }
        }
        snapshot.OverallHealthScore = CalculateHealthScore(insights);
        return insights;
    }

    private static double CalculateHealthScore(List<Insight> insights)
    {
        if (!insights.Any()) return 95;
        double score = 100;
        foreach (var insight in insights)
        {
            score -= insight.Severity switch
            {
                InsightSeverity.Critical => 15,
                InsightSeverity.Warning => 7,
                _ => 0
            };
        }
        return Math.Max(0, Math.Round(score, 0));
    }
}

public interface IInsightRule
{
    Insight? Evaluate(SystemSnapshot snapshot);
}
