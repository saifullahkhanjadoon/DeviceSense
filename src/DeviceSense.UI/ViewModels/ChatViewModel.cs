using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceSense.AI;
using DeviceSense.AI.Models;
using DeviceSense.Core.Models;

namespace DeviceSense.UI.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    private readonly ChatService _chatService;
    private SystemSnapshot? _currentSnapshot;

    [ObservableProperty] private ObservableCollection<ChatMessage> _messages = new();
    [ObservableProperty] private string _inputText = string.Empty;
    [ObservableProperty] private bool _isSending;
    [ObservableProperty] private bool _isApiConfigured;

    public ChatViewModel(ChatService chatService)
    {
        _chatService = chatService;
        AddWelcomeMessage();
    }

    private void AddWelcomeMessage()
    {
        Messages.Add(new ChatMessage
        {
            Role = "assistant",
            Content = "Assalamu Alaikum!\nMain aapka system health assistant hoon. Main aapki help kis tarah kar sakta hoon?",
            Timestamp = DateTime.Now
        });
    }

    public void UpdateSnapshot(SystemSnapshot snapshot)
    {
        _currentSnapshot = snapshot;
    }

    public void Configure(string apiKey, string provider = "gemini")
    {
        _chatService.Configure(apiKey, provider);
        IsApiConfigured = _chatService.IsConfigured;
    }

    [RelayCommand]
    public async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(InputText) || IsSending) return;
        var text = InputText.Trim();
        InputText = string.Empty;

        if (_currentSnapshot == null)
        {
            Messages.Add(new ChatMessage { Role = "assistant", Content = "Data load ho raha hai, thoda wait karein...", Timestamp = DateTime.Now });
            return;
        }

        Messages.Add(new ChatMessage { Role = "user", Content = text, Timestamp = DateTime.Now });
        IsSending = true;

        try
        {
            var response = await _chatService.SendMessageAsync(text, _currentSnapshot);
            Messages.Add(response);
        }
        catch
        {
            Messages.Add(new ChatMessage { Role = "assistant", Content = "Error aa gaya. Please dobara try karein.", Timestamp = DateTime.Now });
        }
        finally { IsSending = false; }
    }

    [RelayCommand]
    public async Task SendQuickMessageAsync(string message)
    {
        InputText = message;
        await SendMessageAsync();
    }

    [RelayCommand]
    public void ClearChat()
    {
        Messages.Clear();
        _chatService.ClearHistory();
        AddWelcomeMessage();
    }
}
