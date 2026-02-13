using System.ComponentModel.DataAnnotations;

namespace ChatBotApi.Models;

public class ChatRequest
{
    [Required(ErrorMessage = "Message is required")]
    [MinLength(1, ErrorMessage = "Message cannot be empty")]
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Optional conversation ID to continue an existing conversation.
    /// If not provided, the message will be treated as part of a new or untracked conversation.
    /// </summary>
    public string? ConversationId { get; set; }
}
