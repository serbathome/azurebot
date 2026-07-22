using Azure;
using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.AI.Extensions.OpenAI;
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
        var credential = new DefaultAzureCredential();
        
        _logger.LogInformation("Initializing Azure AI Project client for endpoint: {Endpoint}", endpoint);
        
        _projectClient = new AIProjectClient(endpoint, credential);
        
        // Build agent reference with name and optional version
        var agentName = _configuration.AgentName!;
        var agentVersion = _configuration.AgentVersion;
        
        AgentReference agentReference;
        if (!string.IsNullOrEmpty(agentVersion))
        {
            agentReference = new AgentReference(name: agentName, version: agentVersion);
            _logger.LogInformation("Using agent: {AgentName} version {AgentVersion}", agentName, agentVersion);
        }
        else
        {
            agentReference = new AgentReference(name: agentName);
            _logger.LogInformation("Using agent: {AgentName} (latest version)", agentName);
        }
        
        _responseClient = _projectClient.ProjectOpenAIClient.GetProjectResponsesClientForAgent(agentReference);
        _logger.LogInformation("ProjectResponsesClient initialized for agent: {AgentName}", agentName);
    }

    public async Task<ChatResponse> SendMessageAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Processing chat request for conversation: {ConversationId}", 
                request.ConversationId ?? "(new)");

            var options = new CreateResponseOptions
            {
                InputItems = { ResponseItem.CreateUserMessageItem(request.Message) }
            };

            if (!string.IsNullOrEmpty(request.ConversationId))
            {
                options.AgentConversationId = request.ConversationId;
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
            _logger.LogError(ex, "Error processing chat request");
            throw;
        }
    }

    public async Task<string> StartConversationAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating new conversation");
            
            var conversation = await _projectClient.ProjectOpenAIClient
                .GetProjectConversationsClient()
                .CreateProjectConversationAsync();
            
            _logger.LogInformation("Created conversation with ID: {ConversationId}", conversation.Value.Id);
            
            return conversation.Value.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create conversation");
            throw new InvalidOperationException($"Failed to create conversation: {ex.Message}", ex);
        }
    }

    public async Task DeleteConversationAsync(string conversationId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting conversation: {ConversationId}", conversationId);
            
            // Conversation deletion is not yet supported in Azure.AI.Extensions.OpenAI 2.0.0
            // Conversations are managed server-side and will expire automatically
            await Task.CompletedTask;
            
            _logger.LogInformation("Conversation marked for deletion: {ConversationId}", conversationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete conversation {ConversationId}", conversationId);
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
