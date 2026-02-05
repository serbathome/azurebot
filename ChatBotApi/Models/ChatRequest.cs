using System.ComponentModel.DataAnnotations;

namespace ChatBotApi.Models;

/// <summary>
/// Represents a chat request with a message.
/// </summary>
public class ChatRequest
{
    /// <summary>
    /// The message text to send to the agent.
    /// </summary>
    [Required(ErrorMessage = "Message is required")]
    [MinLength(1, ErrorMessage = "Message cannot be empty")]
    public string Message { get; set; } = string.Empty;
}
