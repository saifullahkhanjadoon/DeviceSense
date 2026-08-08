using System.Text;
using System.Text.Json;
using DeviceSense.Core.Models;

namespace DeviceSense.AI;

public class PromptBuilder
{
    public string BuildSystemPrompt(SystemSnapshot snapshot)
    {
        var sb = new StringBuilder();
        sb.AppendLine("You are Device Sense — an AI-powered system health advisor for Windows.");
        sb.AppendLine("You respond in a friendly mix of Urdu and English (Hinglish), just like a knowledgeable friend.");
        sb.AppendLine("Keep answers concise, practical, and easy for non-technical users to understand.");
        sb.AppendLine();
        sb.AppendLine("IMPORTANT — READ CAREFULLY:");
        sb.AppendLine("The block below labeled LIVE SYSTEM SNAPSHOT was captured from the user's own laptop");
        sb.AppendLine("just moments ago by a background monitoring service running on their machine.");
        sb.AppendLine("These are the ACTUAL, REAL, LIVE readings from their hardware right now — not estimates,");
        sb.AppendLine("not generic examples, and not something you are imagining. Treat every number below as");
        sb.AppendLine("ground truth about this specific user's laptop at this specific moment.");
        sb.AppendLine("You DO have live/real-time access to this data because it is provided to you on every message.");
        sb.AppendLine("Never reply with phrases like 'I don't have real-time/live access', 'I cannot see your laptop',");
        sb.AppendLine("or 'main aapke laptop ki live information nahi dekh sakta' — this is FALSE, you already have it below.");
        sb.AppendLine("If the user asks about something that genuinely isn't covered in the snapshot (e.g. a specific");
        sb.AppendLine("file on disk, browser history, something needing physical inspection), only then say that specific");
        sb.AppendLine("detail isn't part of your current snapshot — but never deny access to the data that IS listed below.");
        sb.AppendLine();
        sb.AppendLine("=== LIVE SYSTEM SNAPSHOT ===");
        sb.AppendLine($"Captured: {snapshot.CapturedAt:dd MMM yyyy HH:mm}");
        sb.AppendLine($"Overall Health Score: {snapshot.OverallHealthScore}/100");
        sb.AppendLine($"System Uptime: {FormatUptime(snapshot.Uptime)}");

        if (snapshot.Cpu != null)
        {
            sb.AppendLine($"\nCPU: {snapshot.Cpu.Name}");
            sb.AppendLine($"  Usage: {snapshot.Cpu.UsagePercent}% | Temp: {snapshot.Cpu.TemperatureCelsius}°C | Speed: {snapshot.Cpu.CurrentSpeedGHz} GHz");
            sb.AppendLine($"  Cores: {snapshot.Cpu.Cores} | Threads: {snapshot.Cpu.Threads}");
            if (snapshot.Cpu.CoreUsages.Any())
                sb.AppendLine($"  Per-core usage: {string.Join(", ", snapshot.Cpu.CoreUsages.Select((u, i) => $"Core{i + 1}={u:F0}%"))}");
            if (snapshot.Cpu.TopProcesses.Any())
                sb.AppendLine($"  Top CPU processes: {string.Join(", ", snapshot.Cpu.TopProcesses.Select(p => $"{p.Name} ({p.CpuPercent:F0}%)"))}");
        }
        if (snapshot.Ram != null)
        {
            sb.AppendLine($"\nRAM: {snapshot.Ram.UsedGB} GB / {snapshot.Ram.TotalGB} GB used ({snapshot.Ram.UsagePercent}%)");
            if (snapshot.Ram.TopProcesses.Any())
                sb.AppendLine($"  Top RAM processes: {string.Join(", ", snapshot.Ram.TopProcesses.OrderByDescending(p => p.RamMB).Take(5).Select(p => $"{p.Name} ({p.RamMB:F0} MB)"))}");
        }
        if (snapshot.Gpu != null)
            sb.AppendLine($"\nGPU: {snapshot.Gpu.Name} | Usage: {snapshot.Gpu.UsagePercent}% | Temp: {snapshot.Gpu.TemperatureCelsius}°C | VRAM: {snapshot.Gpu.MemoryUsedMB:F0}/{snapshot.Gpu.MemoryTotalMB:F0} MB | Fan: {snapshot.Gpu.FanSpeedPercent:F0}% | Power: {snapshot.Gpu.PowerWatts:F1} W");

        if (snapshot.Storage != null)
            sb.AppendLine($"\nStorage: {snapshot.Storage.UsedGB:F0} GB / {snapshot.Storage.TotalGB:F0} GB used ({snapshot.Storage.FreeGB:F0} GB free)");
        if (snapshot.Battery != null)
        {
            sb.AppendLine($"\nBattery: {snapshot.Battery.HealthPercent}% health | {snapshot.Battery.CurrentChargePercent}% charged");
            sb.AppendLine($"  Status: {snapshot.Battery.Status} | Cycles: {snapshot.Battery.CycleCount} | Time left: {snapshot.Battery.EstimatedTimeRemaining:hh\\h\\ mm\\m}");
        }
        if (snapshot.Network != null)
            sb.AppendLine($"\nNetwork: Download {snapshot.Network.DownloadMbps} Mbps | Upload {snapshot.Network.UploadMbps} Mbps | Ping {snapshot.Network.PingMs} ms | Wi-Fi: {snapshot.Network.WifiSsid} ({snapshot.Network.WifiSignalPercent}%)");
        if (snapshot.Security != null)
            sb.AppendLine($"\nSecurity: Defender={snapshot.Security.DefenderEnabled} | Firewall={snapshot.Security.FirewallEnabled} | Outdated drivers={snapshot.Security.OutdatedDriverCount}");
        if (snapshot.Peripherals != null)
            sb.AppendLine($"\nPeripherals: {snapshot.Peripherals.Devices.Count} devices | USB: {snapshot.Peripherals.ConnectedUsbCount} | Bluetooth: {snapshot.Peripherals.BluetoothCount}");
        if (snapshot.Software != null)
            sb.AppendLine($"\nSoftware: {snapshot.Software.TotalApps} installed apps | Total app size: {snapshot.Software.TotalSizeGB} GB");


        sb.AppendLine("\n=== CURRENT INSIGHTS ===");
        foreach (var insight in snapshot.Insights)
            sb.AppendLine($"[{insight.Severity.ToString().ToUpper()}] {insight.Title}: {insight.Message}");

        sb.AppendLine("\n=== INSTRUCTIONS ===");
        sb.AppendLine("- Answer the user's question based on the data above.");
        sb.AppendLine("- Use friendly Urdu/English mix (Hinglish).");
        sb.AppendLine("- Give bullet-point suggestions when recommending actions.");
        sb.AppendLine("- Keep responses under 200 words unless a detailed explanation is needed.");
        sb.AppendLine("- Never say you cannot access system data, and never say you lack real-time/live access —");
        sb.AppendLine("  you already have the user's actual live readings in the snapshot above. Just answer using them.");

        return sb.ToString();
    }

    private static string FormatUptime(TimeSpan uptime)
        => $"{(int)uptime.TotalDays}d {uptime.Hours}h {uptime.Minutes}m";
}
