using System.ComponentModel.DataAnnotations;

namespace ChatBotApi.Models;

public class ChatRequest
{
    [Required(ErrorMessage = "Message is required")]
    [MinLength(1, ErrorMessage = "Message cannot be empty")]
    public string Message { get; set; } = string.Empty;
}
