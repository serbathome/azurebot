using ChatBotApi.Models;

namespace ChatBotApi.Services;

public interface IAgentService
{
    /// <summary>
    /// Sends a message to the agent and returns the response.
    /// </summary>
    Task<ChatResponse> SendMessageAsync(ChatRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Creates a new conversation and returns the conversation ID.
    /// </summary>
    Task<string> StartConversationAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Deletes an existing conversation.
    /// </summary>
    Task DeleteConversationAsync(string conversationId, CancellationToken cancellationToken = default);
}
