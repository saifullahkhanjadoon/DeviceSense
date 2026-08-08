using Microsoft.Win32;

namespace DeviceSense.UI.Services;

/// <summary>
/// Adds/removes DeviceSense from the current user's Windows startup (Run key) so that
/// "Agent Mode" can come online automatically every time the PC boots and the user logs in,
/// without anyone having to open the app manually. Pairs with TrayIconManager, which keeps
/// the app alive in the system tray instead of fully closing.
/// </summary>
public static class StartupManager
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "DeviceSense";

    public static void EnableStartup()
    {
        try
        {
            var exePath = Environment.ProcessPath ?? System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName;
            if (string.IsNullOrEmpty(exePath)) return;

            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
            // "--background" tells App.xaml.cs to start minimized to the tray instead of
            // popping the full window up every time the PC boots.
            key?.SetValue(AppName, $"\"{exePath}\" --background");
        }
        catch { /* best-effort: if registry write fails (e.g. policy-locked), app still works manually */ }
    }

    public static void DisableStartup()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
            if (key?.GetValue(AppName) != null) key.DeleteValue(AppName);
        }
        catch { }
    }

    public static bool IsStartupEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
            return key?.GetValue(AppName) != null;
        }
        catch { return false; }
    }
}
