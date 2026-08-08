using System.Net;
using System.Text;
using System.Text.Json;
using DeviceSense.Core.Models;

namespace DeviceSense.Core.Services.Admin;

/// <summary>
/// Prototype "Agent mode" host. When enabled, this PC starts a lightweight HTTP listener
/// (no ASP.NET Core needed — System.Net.HttpListener ships with .NET) on a local port and
/// responds to GET /snapshot with this machine's latest SystemSnapshot as JSON.
/// An Admin-mode PC running AdminMonitorService polls this endpoint over the LAN.
///
/// NOTE (prototype scope): no authentication yet. For real deployment later, add a shared
/// secret header or token check before returning data on a shared network.
/// </summary>
public class AgentHostService : IDisposable
{
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = null };

    public bool IsRunning { get; private set; }
    public int Port { get; private set; } = 5577;

    /// <summary>True only when the listener bound to a LAN-reachable prefix (+/*/0.0.0.0).
    /// False when it silently fell back to 127.0.0.1 — which means other PCs on the
    /// network can NEVER reach this agent, regardless of WiFi/hotspot/firewall config.</summary>
    public bool IsLanReachable { get; private set; }

    /// <summary>Supplies the latest SystemSnapshot to serve. Wired up by the UI layer
    /// (e.g. () => mainViewModel.Snapshot) so the agent always reports live data.</summary>
    public Func<SystemSnapshot?>? SnapshotProvider { get; set; }

    public string Start(int port = 5577)
    {
        if (IsRunning) return $"Already running on port {Port}";
        Port = port;

        // Before trying to bind, make sure a URL ACL reservation exists so "http://+:port/"
        // can succeed WITHOUT running the whole app as Administrator. This is the #1 reason
        // agents were unreachable on both WiFi and hotspot: without this reservation,
        // HttpListener silently falls through to 127.0.0.1 (loopback-only) every time.
        TryEnsureUrlAcl(port);
        TryEnsureFirewallRule(port);

        // Try bindings from "most useful" to "always works", and never let an exception
        // here escape — a failure to bind a port must never crash the whole app.
        (string prefix, bool lanReachable)[] prefixesToTry =
        {
            ($"http://+:{port}/", true),           // works on LAN once URL ACL/admin is granted
            ($"http://*:{port}/", true),           // same as above, alternate wildcard form
            ($"http://0.0.0.0:{port}/", true),     // some machines accept this without ACL
            ($"http://127.0.0.1:{port}/", false)   // always works, but only reachable from this PC
        };

        foreach (var (prefix, lanReachable) in prefixesToTry)
        {
            try
            {
                _listener = new HttpListener();
                _listener.Prefixes.Add(prefix);
                _listener.Start();
                IsRunning = true;
                IsLanReachable = lanReachable;
                _cts = new CancellationTokenSource();
                _ = ListenLoopAsync(_cts.Token);
                return lanReachable
                    ? $"Agent mode started on port {port} — reachable from other PCs on the LAN"
                    : $"Started on {port} but LOCAL-ONLY — other PCs on WiFi/hotspot CANNOT reach this agent. " +
                      $"Run the app once as Administrator (or apply the URL ACL reservation) to fix this permanently.";
            }
            catch
            {
                try { _listener?.Close(); } catch { }
                _listener = null;
                // try the next prefix
            }
        }

        IsRunning = false;
        IsLanReachable = false;
        return $"Could not bind port {port} — Agent mode disabled, rest of the app still works fine";
    }

    /// <summary>
    /// Registers "netsh http add urlacl" for this port so a non-elevated process can bind
    /// "http://+:port/". This itself needs elevation to RUN once — so we try it silently via
    /// a UAC-prompted helper process, and simply move on if the user declines or it's already
    /// reserved. After this succeeds once, the agent works LAN-wide on every future launch
    /// without needing "Run as Administrator" again.
    /// </summary>
    private static void TryEnsureUrlAcl(int port)
    {
        try
        {
            var check = new System.Diagnostics.ProcessStartInfo("netsh", "http show urlacl")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var checkProc = System.Diagnostics.Process.Start(check);
            var output = checkProc!.StandardOutput.ReadToEnd();
            checkProc.WaitForExit(3000);
            if (output.Contains($":{port}/")) return; // already reserved

            var addAcl = new System.Diagnostics.ProcessStartInfo("netsh",
                $"http add urlacl url=http://+:{port}/ user=Everyone")
            {
                UseShellExecute = true,
                Verb = "runas", // triggers one UAC prompt; harmless if user cancels
                CreateNoWindow = true,
                WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
            };
            using var addProc = System.Diagnostics.Process.Start(addAcl);
            addProc?.WaitForExit(15000);
        }
        catch
        {
            // No admin available right now (e.g. UAC declined) — Start() will fall back
            // to loopback and the status text will tell the user exactly why.
        }
    }

    /// <summary>
    /// Adds an inbound Windows Firewall rule for this port on ALL profiles (Domain/Private/Public).
    /// Hotspot connections are almost always classified as "Public" by Windows, and the default
    /// Public-profile firewall blocks unsolicited inbound traffic — so even with the URL ACL fixed,
    /// an admin PC on a hotspot still couldn't reach this agent without this rule.
    /// </summary>
    private static void TryEnsureFirewallRule(int port)
    {
        try
        {
            var ruleName = "DeviceSense Agent";
            var check = new System.Diagnostics.ProcessStartInfo("netsh",
                $"advfirewall firewall show rule name=\"{ruleName}\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var checkProc = System.Diagnostics.Process.Start(check);
            var output = checkProc!.StandardOutput.ReadToEnd();
            checkProc.WaitForExit(3000);
            if (output.Contains(port.ToString())) return; // rule already exists

            var addRule = new System.Diagnostics.ProcessStartInfo("netsh",
                $"advfirewall firewall add rule name=\"{ruleName}\" dir=in action=allow protocol=TCP localport={port} profile=any")
            {
                UseShellExecute = true,
                Verb = "runas",
                CreateNoWindow = true,
                WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
            };
            using var addProc = System.Diagnostics.Process.Start(addRule);
            addProc?.WaitForExit(15000);
        }
        catch
        {
            // If the user declines the UAC prompt, the agent still runs — it just may stay
            // unreachable on Public-profile networks until the rule is added manually.
        }
    }

    public void Stop()
    {
        IsRunning = false;
        _cts?.Cancel();
        try { _listener?.Stop(); _listener?.Close(); } catch { }
        _listener = null;
    }

    private async Task ListenLoopAsync(CancellationToken token)
    {
        while (_listener != null && _listener.IsListening && !token.IsCancellationRequested)
        {
            try
            {
                var ctx = await _listener.GetContextAsync();
                _ = HandleRequestAsync(ctx);
            }
            catch (Exception) when (token.IsCancellationRequested) { break; }
            catch { /* keep listening even if a single request misbehaves */ }
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext ctx)
    {
        try
        {
            if (ctx.Request.Url?.AbsolutePath.Equals("/snapshot", StringComparison.OrdinalIgnoreCase) == true)
            {
                var snapshot = SnapshotProvider?.Invoke();
                var json = JsonSerializer.Serialize(snapshot, JsonOptions);
                var bytes = Encoding.UTF8.GetBytes(json);
                ctx.Response.ContentType = "application/json";
                ctx.Response.StatusCode = 200;
                await ctx.Response.OutputStream.WriteAsync(bytes, 0, bytes.Length);
            }
            else if (ctx.Request.Url?.AbsolutePath.Equals("/ping", StringComparison.OrdinalIgnoreCase) == true)
            {
                var bytes = Encoding.UTF8.GetBytes($"{{\"machine\":\"{Environment.MachineName}\"}}");
                ctx.Response.ContentType = "application/json";
                ctx.Response.StatusCode = 200;
                await ctx.Response.OutputStream.WriteAsync(bytes, 0, bytes.Length);
            }
            else
            {
                ctx.Response.StatusCode = 404;
            }
        }
        catch { ctx.Response.StatusCode = 500; }
        finally { ctx.Response.OutputStream.Close(); }
    }

    public void Dispose() => Stop();
}
