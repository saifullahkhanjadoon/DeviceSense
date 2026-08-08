using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DeviceSense.UI.ViewModels;

namespace DeviceSense.UI.Views;

public partial class ChatView : UserControl
{
    private ChatViewModel? _vm;

    public ChatView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is ChatViewModel vm)
        {
            _vm = vm;
            MessagesPanel.ItemsSource = vm.Messages;
            vm.Messages.CollectionChanged += (_, _) => ScrollToBottom();
        }
    }

    private void ScrollToBottom()
    {
        Dispatcher.InvokeAsync(() => MessagesScrollViewer.ScrollToBottom(),
            System.Windows.Threading.DispatcherPriority.Background);
    }

    private async void SendButton_Click(object sender, RoutedEventArgs e)
    {
        if (_vm == null) return;
        _vm.InputText = MessageInput.Text;
        MessageInput.Text = string.Empty;
        await _vm.SendMessageAsync();
    }

    private async void Input_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
        {
            e.Handled = true;
            if (_vm == null) return;
            _vm.InputText = MessageInput.Text;
            MessageInput.Text = string.Empty;
            await _vm.SendMessageAsync();
        }
    }

    private async void QuickMsg_Click(object sender, RoutedEventArgs e)
    {
        if (_vm == null || sender is not Button btn) return;
        await _vm.SendQuickMessageAsync(btn.Tag?.ToString() ?? string.Empty);
    }

    private void ChatMenu_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = "Clear Chat" });
        ((MenuItem)menu.Items[0]!).Click += (_, _) => _vm?.ClearChat();
        menu.Items.Add(new MenuItem { Header = "Configure API Key..." });
        ((MenuItem)menu.Items[1]!).Click += (_, _) => ShowApiKeyDialog();
        menu.IsOpen = true;
    }

    private void ShowApiKeyDialog()
    {
        var win = new Window
        {
            Title = "Configure AI API Key", Width = 420, Height = 220,
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(26, 29, 39)),
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Owner = Window.GetWindow(this), ResizeMode = ResizeMode.NoResize,
            WindowStyle = WindowStyle.ToolWindow
        };
        var sp = new StackPanel { Margin = new Thickness(20) };
        sp.Children.Add(new TextBlock { Text = "Enter your Gemini or Claude API key:", Foreground = System.Windows.Media.Brushes.White, Margin = new Thickness(0, 0, 0, 8) });
        var tb = new TextBox { Style = (Style)Application.Current.FindResource("SearchBoxStyle"), Margin = new Thickness(0, 0, 0, 8) };
        sp.Children.Add(tb);
        var providerSp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
        var rb1 = new RadioButton { Content = "Google Gemini", Foreground = System.Windows.Media.Brushes.White, IsChecked = true, Margin = new Thickness(0, 0, 16, 0) };
        var rb2 = new RadioButton { Content = "Anthropic Claude", Foreground = System.Windows.Media.Brushes.White };
        providerSp.Children.Add(rb1); providerSp.Children.Add(rb2);
        sp.Children.Add(providerSp);
        var savBtn = new Button { Content = "Save", Style = (Style)Application.Current.FindResource("PrimaryButtonStyle"), HorizontalAlignment = HorizontalAlignment.Left };
        savBtn.Click += (_, _) =>
        {
            var key = tb.Text.Trim();
            var provider = rb1.IsChecked == true ? "gemini" : "claude";
            if (!string.IsNullOrEmpty(key))
            {
                _vm?.Configure(key, provider);
                // BUGFIX: pehle yahan sirf in-memory Configure() call hota tha,
                // disk pe save nahi hota tha — app restart hone par key gayab ho
                // jati thi. Ab SettingsView jaisa hi appsettings.json mein save karte hain.
                try
                {
                    var configDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeviceSense");
                    System.IO.Directory.CreateDirectory(configDir);
                    var configPath = System.IO.Path.Combine(configDir, "appsettings.json");
                    var json = System.Text.Json.JsonSerializer.Serialize(new { ApiKey = key, Provider = provider });
                    System.IO.File.WriteAllText(configPath, json);
                }
                catch { }
                win.Close();
            }
        };
        sp.Children.Add(savBtn);
        win.Content = sp;
        win.ShowDialog();
    }
}
