using ChatBotApi.Configuration;
using ChatBotApi.Models;
using Microsoft.Extensions.Options;

namespace ChatBotApi.Services;

public class MockAgentService : IAgentService
{
    private readonly AgentConfiguration _configuration;
    private readonly ILogger<MockAgentService> _logger;
    private static readonly HashSet<string> _activeConversations = new();
    private static readonly string[] _mockResponses = new[]
    {
        "I'm a mock agent. I received your message: '{0}'",
        "Thank you for your message: '{0}'. This is a simulated response.",
        "Mock agent here! I'm processing: '{0}'",
        "I understand you said: '{0}'. This is just a test response.",
        "Your message '{0}' has been received by the mock agent."
    };

    public MockAgentService(IOptions<AgentConfiguration> configuration, ILogger<MockAgentService> logger)
    {
        _configuration = configuration.Value;
        _logger = logger;
    }

    public async Task<ChatResponse> SendMessageAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Mock agent received message: {Message} (conversation: {ConversationId})", 
            request.Message, request.ConversationId ?? "(none)");
        
        if (_configuration.MockResponseDelayMs > 0)
        {
            await Task.Delay(_configuration.MockResponseDelayMs, cancellationToken);
        }
        
        var responseMessage = GenerateMockResponse(request.Message);
        _logger.LogInformation("Mock agent sending response: {Response}", responseMessage);
        
        return new ChatResponse
        {
            Message = responseMessage,
            ConversationId = request.ConversationId
        };
    }

    public Task<string> StartConversationAsync(CancellationToken cancellationToken = default)
    {
        var conversationId = $"mock-conv-{Guid.NewGuid():N}";
        _activeConversations.Add(conversationId);
        _logger.LogInformation("Mock agent created conversation: {ConversationId}", conversationId);
        return Task.FromResult(conversationId);
    }

    public Task DeleteConversationAsync(string conversationId, CancellationToken cancellationToken = default)
    {
        _activeConversations.Remove(conversationId);
        _logger.LogInformation("Mock agent deleted conversation: {ConversationId}", conversationId);
        return Task.CompletedTask;
    }

    private string GenerateMockResponse(string userMessage)
    {
        var random = new Random();
        var template = _mockResponses[random.Next(_mockResponses.Length)];   
        return string.Format(template, userMessage);
    }
}
