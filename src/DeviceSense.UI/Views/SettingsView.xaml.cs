using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class SettingsView : UserControl
{
    public SettingsView() { InitializeComponent(); }

    private void SaveApiKey_Click(object sender, RoutedEventArgs e)
    {
        var key = ApiKeyBox.Password.Trim();
        if (string.IsNullOrEmpty(key))
        {
            ApiSaveStatus.Text = "Please enter a valid API key.";
            ApiSaveStatus.Foreground = new SolidColorBrush(Color.FromRgb(244, 67, 54));
            return;
        }
        var provider = ProviderCombo.SelectedIndex == 0 ? "gemini" : "claude";
        var chatVm = App.Services.GetService(typeof(ChatViewModel)) as ChatViewModel;
        chatVm?.Configure(key, provider);
        // Save to config
        try
        {
            var configDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeviceSense");
            Directory.CreateDirectory(configDir);
            var configPath = Path.Combine(configDir, "appsettings.json");
            var json = System.Text.Json.JsonSerializer.Serialize(new { ApiKey = key, Provider = provider });
            File.WriteAllText(configPath, json);
        }
        catch { }
        ApiSaveStatus.Text = "API key saved successfully.";
        ApiSaveStatus.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80));
    }
}
