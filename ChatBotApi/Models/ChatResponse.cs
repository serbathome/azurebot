namespace ChatBotApi.Models;

/// <summary>
/// Represents a chat response with a message.
/// </summary>
public class ChatResponse
{
    /// <summary>
    /// The response message from the agent.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
