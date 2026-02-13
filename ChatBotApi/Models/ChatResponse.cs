namespace ChatBotApi.Models;

public class ChatResponse
{
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// The conversation ID associated with this response.
    /// Use this ID in subsequent requests to continue the conversation.
    /// </summary>
    public string? ConversationId { get; set; }
}
