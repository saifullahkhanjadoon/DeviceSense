namespace DeviceSense.Core.Models.Battery;

public class BatteryInfo
{
    public double HealthPercent { get; set; }
    public double CurrentChargePercent { get; set; }
    public double FullChargeCapacityMWh { get; set; }
    public double DesignCapacityMWh { get; set; }
    public int CycleCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public TimeSpan EstimatedTimeRemaining { get; set; }
    public double VoltageV { get; set; }
    public double TemperatureCelsius { get; set; }
    public DateTime ManufactureDate { get; set; }
    public string BatteryType { get; set; } = "Li-ion";
    public List<BatteryLevelPoint> LevelHistory { get; set; } = new();
    public List<BatteryHealthPoint> HealthHistory { get; set; } = new();
    public List<BatteryUsageCategory> UsageBreakdown { get; set; } = new();
    public string EstimatedReplacementNote { get; set; } = string.Empty;
}

public class BatteryLevelPoint
{
    public DateTime Time { get; set; }
    public double LevelPercent { get; set; }
}

public class BatteryHealthPoint
{
    public DateTime Date { get; set; }
    public double HealthPercent { get; set; }
}

public class BatteryUsageCategory
{
    public string Name { get; set; } = string.Empty;
    public double Percent { get; set; }
    public string Color { get; set; } = string.Empty;
}
