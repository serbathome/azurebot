namespace ChatBotApi.Models;

/// <summary>
/// Represents a chat response with a thread ID and message.
/// </summary>
public class ChatResponse
{
    /// <summary>
    /// The unique identifier for the conversation thread.
    /// </summary>
    public string Thread { get; set; } = string.Empty;

    /// <summary>
    /// The response message from the agent.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
