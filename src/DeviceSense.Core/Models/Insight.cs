namespace DeviceSense.Core.Models;

public enum InsightSeverity { Good, Warning, Critical }

public class Insight
{
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public InsightSeverity Severity { get; set; }
    public string SuggestedAction { get; set; } = string.Empty;
    public string ActionLabel { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
}
