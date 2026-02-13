using Azure;
using Azure.AI.Projects;
using Azure.AI.Projects.OpenAI;
using Azure.Identity;
using ChatBotApi.Configuration;
using ChatBotApi.Models;
using Microsoft.Extensions.Options;
using OpenAI.Responses;

#pragma warning disable OPENAI001

namespace ChatBotApi.Services;

public class AzureAgentService : IAgentService
{
    private readonly AgentConfiguration _configuration;
    private readonly ILogger<AzureAgentService> _logger;
    private readonly AIProjectClient _projectClient;
    private readonly ProjectResponsesClient _responseClient;

    public AzureAgentService(IOptions<AgentConfiguration> configuration, ILogger<AzureAgentService> logger)
    {
        _configuration = configuration.Value;
        _logger = logger;
        
        ValidateConfiguration();
        
        var endpoint = new Uri(_configuration.AzureAIProjectEndpoint!);
        _logger.LogInformation("Initializing Azure AI Project client for endpoint: {Endpoint}", endpoint);
        
        _projectClient = new AIProjectClient(endpoint: endpoint, tokenProvider: new DefaultAzureCredential());
        
        _logger.LogInformation("Retrieving agent: {AgentName}", _configuration.AgentName);
        var agentRecord = _projectClient.Agents.GetAgent(_configuration.AgentName!);
        _logger.LogInformation("Agent retrieved (name: {Name}, id: {Id})", agentRecord.Value.Name, agentRecord.Value.Id);
        
        _responseClient = _projectClient.OpenAI.GetProjectResponsesClientForAgent(agentRecord.Value);
    }

    public async Task<ChatResponse> SendMessageAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Processing Azure AI chat request for conversation: {ConversationId}", 
                request.ConversationId ?? "(new)");

            var options = new CreateResponseOptions
            {
                InputItems = { ResponseItem.CreateUserMessageItem(request.Message) }
            };
            
            // If conversation ID is provided, associate the response with that conversation
            if (!string.IsNullOrEmpty(request.ConversationId))
            {
                // Use SetAgentConversationId extension method
                CreateResponseOptionsExtensions.set_AgentConversationId(options, request.ConversationId);
            }

            var response = await _responseClient.CreateResponseAsync(options, cancellationToken);
            var responseText = response.Value.GetOutputText();
            
            _logger.LogInformation("Successfully retrieved agent response");
            
            return new ChatResponse
            {
                Message = responseText,
                ConversationId = request.ConversationId
            };
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Azure API request failed: {Status} - {Message}", ex.Status, ex.Message);
            throw new InvalidOperationException($"Azure AI request failed: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Azure AI chat request");
            throw;
        }
    }

    public async Task<string> StartConversationAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating new conversation");
            
            var conversation = await _projectClient.OpenAI.Conversations
                .CreateProjectConversationAsync(cancellationToken: cancellationToken);
            
            _logger.LogInformation("Created conversation with ID: {ConversationId}", conversation.Value.Id);
            
            return conversation.Value.Id;
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Failed to create conversation: {Status} - {Message}", ex.Status, ex.Message);
            throw new InvalidOperationException($"Failed to create conversation: {ex.Message}", ex);
        }
    }

    public async Task DeleteConversationAsync(string conversationId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting conversation: {ConversationId}", conversationId);
            
            await _projectClient.OpenAI.Conversations.DeleteConversationAsync(conversationId);
            
            _logger.LogInformation("Deleted conversation: {ConversationId}", conversationId);
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Failed to delete conversation {ConversationId}: {Status} - {Message}", 
                conversationId, ex.Status, ex.Message);
            throw new InvalidOperationException($"Failed to delete conversation: {ex.Message}", ex);
        }
    }

    private void ValidateConfiguration()
    {
        var errors = new List<string>();
        
        if (string.IsNullOrEmpty(_configuration.AzureAIProjectEndpoint))
        {
            errors.Add("AzureAIProjectEndpoint is required when MockMode is false");
        }
        else if (!Uri.TryCreate(_configuration.AzureAIProjectEndpoint, UriKind.Absolute, out _))
        {
            errors.Add($"AzureAIProjectEndpoint is not a valid URL: {_configuration.AzureAIProjectEndpoint}");
        }
        
        if (string.IsNullOrEmpty(_configuration.AgentName))
        {
            errors.Add("AgentName is required when MockMode is false");
        }
        
        if (errors.Any())
        {
            var errorMessage = string.Join("; ", errors);
            _logger.LogError("Azure configuration validation failed: {Errors}", errorMessage);
            throw new InvalidOperationException($"Azure AI configuration is invalid: {errorMessage}");
        }
        
        _logger.LogInformation("Azure AI configuration validated successfully");
    }
}
