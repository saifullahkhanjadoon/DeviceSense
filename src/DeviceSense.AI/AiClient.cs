using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using DeviceSense.AI.Models;

namespace DeviceSense.AI;

public class AiClient : IDisposable
{
    private readonly HttpClient _http;
    private string _apiKey = string.Empty;
    private string _provider = "gemini";
    private bool _disposed;

    public AiClient()
    {
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
    }

    public void Configure(string apiKey, string provider = "gemini")
    {
        _apiKey = apiKey;
        _provider = provider.ToLower();
    }

    public bool IsConfigured => !string.IsNullOrEmpty(_apiKey);

    public async Task<ChatResponse> SendAsync(string systemPrompt, List<ChatMessage> history, string userMessage)
    {
        if (!IsConfigured)
            return new ChatResponse { Success = false, Error = "API key not configured. Please add your Gemini or Claude API key in Settings." };

        try
        {
            return _provider == "claude"
                ? await SendClaudeAsync(systemPrompt, history, userMessage)
                : await SendGeminiAsync(systemPrompt, history, userMessage);
        }
        catch (Exception ex)
        {
            return new ChatResponse { Success = false, Error = $"AI Error: {ex.Message}" };
        }
    }

    private async Task<ChatResponse> SendGeminiAsync(string systemPrompt, List<ChatMessage> history, string userMessage)
    {
        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("x-goog-api-key", _apiKey);

        var contents = new List<object>();
        foreach (var msg in history.TakeLast(10))
            contents.Add(new { role = msg.Role == "assistant" ? "model" : "user", parts = new[] { new { text = msg.Content } } });
        contents.Add(new { role = "user", parts = new[] { new { text = userMessage } } });

        var payload = new
        {
            system_instruction = new { parts = new[] { new { text = systemPrompt } } },
            contents,
            generationConfig = new { maxOutputTokens = 500, temperature = 0.7 }
        };

        var response = await _http.PostAsJsonAsync(
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent", payload);
        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
        {
            var errorMsg = doc.RootElement.TryGetProperty("error", out var err) && err.TryGetProperty("message", out var em)
                ? em.GetString() : "No response from Gemini.";
            return new ChatResponse { Success = false, Error = errorMsg };
        }

        var content = candidates[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "";
        return new ChatResponse { Content = content, Success = true };
    }

    private async Task<ChatResponse> SendClaudeAsync(string systemPrompt, List<ChatMessage> history, string userMessage)
    {
        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("x-api-key", _apiKey);
        _http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        var messages = new List<object>();
        foreach (var msg in history.TakeLast(10))
            messages.Add(new { role = msg.Role, content = msg.Content });
        messages.Add(new { role = "user", content = userMessage });

        var payload = new { model = "claude-3-haiku-20240307", system = systemPrompt, messages, max_tokens = 500 };
        var response = await _http.PostAsJsonAsync("https://api.anthropic.com/v1/messages", payload);
        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        var content = doc.RootElement.GetProperty("content")[0].GetProperty("text").GetString() ?? "";
        return new ChatResponse { Content = content, Success = true };
    }

    public void Dispose() { if (!_disposed) { _disposed = true; _http.Dispose(); } }
}
