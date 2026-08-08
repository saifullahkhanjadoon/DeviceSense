using DeviceSense.Core.Models;

namespace DeviceSense.Core.Models.Network;

/// <summary>
/// Represents one PC on the LAN that the admin is monitoring (an "Agent" machine).
/// This is a prototype model — enough to add a device, poll it, and show its status.
/// </summary>
public class RemoteDevice
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public int Port { get; set; } = 5577;

    public bool IsOnline { get; set; }
    public DateTime? LastSeen { get; set; }
    public string? LastError { get; set; }

    /// <summary>The most recent snapshot fetched from this device's agent endpoint.</summary>
    public SystemSnapshot? LastSnapshot { get; set; }

    public string Endpoint => $"http://{IpAddress}:{Port}/snapshot";
}
