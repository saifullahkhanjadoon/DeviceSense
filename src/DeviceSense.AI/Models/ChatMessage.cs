namespace DeviceSense.AI.Models;

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public bool IsUser => Role == "user";
    public bool IsAssistant => Role == "assistant";
}

public class ChatResponse
{
    public string Content { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Error { get; set; }
}
