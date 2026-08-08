using System.Windows;
using Forms = System.Windows.Forms;

namespace DeviceSense.UI.Services;

/// <summary>
/// Manages a system tray icon so DeviceSense can run quietly in the background once Agent
/// Mode is on. Closing the window minimizes to tray instead of exiting the process, so the
/// Admin keeps getting live readings from this PC even if the user "closes" the window.
/// Right-click the tray icon -> Exit is the real way to stop the app (and Agent Mode).
/// </summary>
public class TrayIconManager : IDisposable
{
    private Forms.NotifyIcon? _notifyIcon;
    private readonly Window _window;

    public TrayIconManager(Window window)
    {
        _window = window;
    }

    public void Initialize()
    {
        var exePath = Environment.ProcessPath ?? System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName;
        var icon = (!string.IsNullOrEmpty(exePath) ? System.Drawing.Icon.ExtractAssociatedIcon(exePath) : null)
                   ?? System.Drawing.SystemIcons.Application;

        _notifyIcon = new Forms.NotifyIcon
        {
            Icon = icon,
            Visible = true,
            Text = "DeviceSense — Agent Mode running"
        };

        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Open DeviceSense", null, (_, _) => ShowWindow());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => ExitApp());
        _notifyIcon.ContextMenuStrip = menu;
        _notifyIcon.DoubleClick += (_, _) => ShowWindow();

        _window.Closing += Window_Closing;
        _window.StateChanged += Window_StateChanged;
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        // Don't actually exit — minimize to tray so Agent Mode keeps serving the Admin.
        e.Cancel = true;
        _window.Hide();
        _notifyIcon?.ShowBalloonTip(2000, "DeviceSense", "Still running in the background — Agent Mode stays on.", Forms.ToolTipIcon.Info);
    }

    private void Window_StateChanged(object? sender, EventArgs e)
    {
        if (_window.WindowState == WindowState.Minimized)
            _window.Hide();
    }

    private void ShowWindow()
    {
        _window.Show();
        _window.WindowState = WindowState.Normal;
        _window.Activate();
    }

    private void ExitApp()
    {
        _notifyIcon!.Visible = false;
        _notifyIcon.Dispose();
        _window.Closing -= Window_Closing;
        System.Windows.Application.Current.Shutdown();
    }

    public void Dispose()
    {
        _notifyIcon?.Dispose();
    }
}
