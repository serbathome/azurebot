using ChatBotApi.Models;

namespace ChatBotApi.Services;

public interface IAgentService
{
    Task<ChatResponse> SendMessageAsync(ChatRequest request, CancellationToken cancellationToken = default);
}
