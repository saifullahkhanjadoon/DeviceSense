namespace DeviceSense.Core.Models.Storage;

public class StorageInfo
{
    public List<DriveInfo2> Drives { get; set; } = new();
    public List<StorageCategory> Categories { get; set; } = new();
    public double TotalGB { get; set; }
    public double UsedGB { get; set; }
    public double FreeGB { get; set; }
    public List<LargeFile> LargeFiles { get; set; } = new();
    public double JunkFilesGB { get; set; }
}

public class DriveInfo2
{
    public string Letter { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string DriveType { get; set; } = string.Empty;
    public double TotalGB { get; set; }
    public double UsedGB { get; set; }
    public double FreeGB { get; set; }
    public double FreePercent { get; set; }
    public bool SmartHealthy { get; set; } = true;
    public string SmartStatus { get; set; } = "OK";
    public double ReadSpeedMBps { get; set; }
    public double WriteSpeedMBps { get; set; }
}

public class StorageCategory
{
    public string Name { get; set; } = string.Empty;
    public double SizeGB { get; set; }
    public double Percent { get; set; }
    public string Color { get; set; } = string.Empty;
}

public class LargeFile
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public double SizeMB { get; set; }
    public DateTime LastModified { get; set; }
}
