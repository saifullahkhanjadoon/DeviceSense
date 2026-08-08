using System.Text.Json;
using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Network;

namespace DeviceSense.Core.Services.Admin;

/// <summary>
/// Prototype "Admin mode" controller. Keeps a list of RemoteDevice entries (other PCs on the
/// LAN running DeviceSense in Agent mode) and polls each one's /snapshot endpoint via HttpClient.
/// This is intentionally simple (manual IP entry, in-memory list, sequential polling) so it's
/// easy to extend later — e.g. swap in UDP auto-discovery, persist the device list, add auth.
/// </summary>
public class AdminMonitorService
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(4) };
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public List<RemoteDevice> Devices { get; } = new();

    public RemoteDevice AddDevice(string name, string ip, int port = 5577)
    {
        var device = new RemoteDevice { Name = string.IsNullOrWhiteSpace(name) ? ip : name, IpAddress = ip, Port = port };
        Devices.Add(device);
        return device;
    }

    public void RemoveDevice(string id) => Devices.RemoveAll(d => d.Id == id);

    /// <summary>Polls every registered device in parallel and updates its online status + snapshot.</summary>
    public async Task RefreshAllAsync()
    {
        var tasks = Devices.Select(RefreshOneAsync);
        await Task.WhenAll(tasks);
    }

    private async Task RefreshOneAsync(RemoteDevice device)
    {
        try
        {
            var json = await _http.GetStringAsync(device.Endpoint);
            var snapshot = JsonSerializer.Deserialize<SystemSnapshot>(json, JsonOptions);
            device.LastSnapshot = snapshot;
            device.IsOnline = true;
            device.LastSeen = DateTime.Now;
            device.LastError = null;
        }
        catch (Exception ex)
        {
            device.IsOnline = false;
            device.LastError = ex switch
            {
                TaskCanceledException => "Timed out — PC may be off, asleep, or blocked by a firewall/AP-isolation",
                HttpRequestException hre when hre.InnerException is System.Net.Sockets.SocketException se
                    && se.SocketErrorCode == System.Net.Sockets.SocketError.ConnectionRefused
                    => "Connection refused — Agent isn't listening on this port (check it's enabled on that PC)",
                HttpRequestException => "Unreachable — check IP is correct and both PCs are on the same network",
                _ => $"Unreachable — {ex.Message}"
            };
        }
    }
}
