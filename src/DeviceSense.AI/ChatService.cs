using DeviceSense.AI.Models;
using DeviceSense.Core.Models;

namespace DeviceSense.AI;

public class ChatService : IDisposable
{
    private readonly AiClient _client;
    private readonly PromptBuilder _promptBuilder;
    private readonly List<ChatMessage> _history = new();
    private bool _disposed;

    public ChatService(AiClient client, PromptBuilder promptBuilder)
    {
        _client = client;
        _promptBuilder = promptBuilder;
    }

    public bool IsConfigured => _client.IsConfigured;
    public IReadOnlyList<ChatMessage> History => _history.AsReadOnly();

    public void Configure(string apiKey, string provider = "gemini") => _client.Configure(apiKey, provider);

    public async Task<ChatMessage> SendMessageAsync(string userMessage, SystemSnapshot snapshot)
    {
        var userMsg = new ChatMessage { Role = "user", Content = userMessage, Timestamp = DateTime.Now };
        _history.Add(userMsg);

        ChatMessage assistantMsg;
        if (!_client.IsConfigured)
        {
            assistantMsg = new ChatMessage
            {
                Role = "assistant",
                Content = "API key configure karein Settings mein. Gemini ya Claude ka key add karein AI Advisor use karne ke liye.",
                Timestamp = DateTime.Now
            };
        }
        else
        {
            var systemPrompt = _promptBuilder.BuildSystemPrompt(snapshot);
            var response = await _client.SendAsync(systemPrompt, _history.SkipLast(1).ToList(), userMessage);
            assistantMsg = new ChatMessage
            {
                Role = "assistant",
                Content = response.Success ? response.Content : $"Error: {response.Error}",
                Timestamp = DateTime.Now
            };
        }
        _history.Add(assistantMsg);
        return assistantMsg;
    }

    public void ClearHistory() => _history.Clear();

    public void Dispose() { if (!_disposed) { _disposed = true; _client.Dispose(); } }
}
