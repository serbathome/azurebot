# Azure AI Foundry Integration Guide

## Overview
This guide explains how to implement the Azure AI Foundry agent integration in the `AzureAgentService.cs` file.

## Prerequisites

1. Azure AI Foundry project created
2. Persistent agent deployed in Azure AI Foundry
3. Model deployed (e.g., GPT-4o)
4. Azure credentials configured

## Step 1: Add NuGet Packages

```powershell
cd ChatBotApi
dotnet add package Azure.AI.Projects
dotnet add package Azure.AI.OpenAI  
dotnet add package Azure.Identity
dotnet add package Microsoft.Agents.AI
```

## Step 2: Implementation Example

Replace the content of `Services/AzureAgentService.cs` with the following implementation:

```csharp
using Azure.AI.Projects;
using Azure.Identity;
using ChatBotApi.Configuration;
using ChatBotApi.Models;
using Microsoft.Extensions.Options;

namespace ChatBotApi.Services;

public class AzureAgentService : IAgentService, IDisposable
{
    private readonly AgentConfiguration _configuration;
    private readonly ILogger<AzureAgentService> _logger;
    private readonly Lazy<PersistentAgentsClient> _clientLazy;
    private readonly Dictionary<string, string> _threadCache = new();

    public AzureAgentService(
        IOptions<AgentConfiguration> configuration, 
        ILogger<AzureAgentService> logger)
    {
        _configuration = configuration.Value;
        _logger = logger;
        
        // Initialize client lazily to avoid startup delays
        _clientLazy = new Lazy<PersistentAgentsClient>(() => 
        {
            ValidateConfiguration();
            
            var endpoint = new Uri(_configuration.AzureAIEndpoint!);
            var credential = CreateCredential();
            
            return new PersistentAgentsClient(endpoint, credential);
        });
    }

    public async Task<ChatResponse> SendMessageAsync(
        ChatRequest request, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Processing chat request for thread {ThreadId}", 
                request.Thread);

            var client = _clientLazy.Value;
            
            // Get or create thread
            var threadId = await GetOrCreateThreadAsync(
                request.Thread, 
                cancellationToken);
            
            // Add user message to thread
            await client.AddMessageAsync(
                threadId,
                MessageRole.User,
                request.Message,
                cancellationToken: cancellationToken);
            
            _logger.LogDebug(
                "Added message to thread {ThreadId}", 
                threadId);
            
            // Run the agent
            var agentId = _configuration.AzureAIAgentId!;
            var run = await client.CreateRunAsync(
                threadId,
                agentId,
                cancellationToken: cancellationToken);
            
            _logger.LogDebug(
                "Started agent run {RunId} on thread {ThreadId}", 
                run.Id, 
                threadId);
            
            // Wait for completion with polling
            while (!run.Status.IsTerminal)
            {
                await Task.Delay(500, cancellationToken);
                run = await client.GetRunAsync(
                    threadId, 
                    run.Id, 
                    cancellationToken: cancellationToken);
                
                _logger.LogDebug(
                    "Agent run {RunId} status: {Status}", 
                    run.Id, 
                    run.Status);
            }
            
            if (run.Status != RunStatus.Completed)
            {
                _logger.LogError(
                    "Agent run failed with status: {Status}", 
                    run.Status);
                throw new InvalidOperationException(
                    $"Agent run failed with status: {run.Status}");
            }
            
            // Get the latest message from the thread
            var messages = await client.GetMessagesAsync(
                threadId,
                limit: 1,
                order: MessageOrder.Descending,
                cancellationToken: cancellationToken);
            
            var latestMessage = messages.Value.FirstOrDefault();
            if (latestMessage == null)
            {
                throw new InvalidOperationException(
                    "No response from agent");
            }
            
            var responseText = ExtractMessageText(latestMessage);
            
            _logger.LogInformation(
                "Successfully processed request for thread {ThreadId}", 
                request.Thread);
            
            return new ChatResponse
            {
                Thread = request.Thread,
                Message = responseText
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, 
                "Error processing chat request for thread {ThreadId}", 
                request.Thread);
            throw;
        }
    }

    private async Task<string> GetOrCreateThreadAsync(
        string userThreadId, 
        CancellationToken cancellationToken)
    {
        // Check cache first
        if (_threadCache.TryGetValue(userThreadId, out var cachedThreadId))
        {
            _logger.LogDebug(
                "Using cached thread ID {ThreadId} for user thread {UserThreadId}", 
                cachedThreadId, 
                userThreadId);
            return cachedThreadId;
        }
        
        // Create new thread
        var client = _clientLazy.Value;
        var thread = await client.CreateThreadAsync(
            metadata: new Dictionary<string, string>
            {
                { "userThreadId", userThreadId }
            },
            cancellationToken: cancellationToken);
        
        _threadCache[userThreadId] = thread.Id;
        
        _logger.LogInformation(
            "Created new thread {ThreadId} for user thread {UserThreadId}", 
            thread.Id, 
            userThreadId);
        
        return thread.Id;
    }

    private string ExtractMessageText(ThreadMessage message)
    {
        // Extract text from message content
        var textContent = message.ContentItems
            .OfType<MessageTextContent>()
            .FirstOrDefault();
        
        return textContent?.Text ?? string.Empty;
    }

    private DefaultAzureCredential CreateCredential()
    {
        // DefaultAzureCredential tries multiple methods:
        // 1. Environment variables (if service principal configured)
        // 2. Managed Identity (when running in Azure)
        // 3. Azure CLI (az login)
        // 4. Visual Studio
        // 5. Visual Studio Code
        
        var options = new DefaultAzureCredentialOptions();
        
        if (!string.IsNullOrEmpty(_configuration.AzureTenantId))
        {
            options.TenantId = _configuration.AzureTenantId;
        }
        
        return new DefaultAzureCredential(options);
    }

    private void ValidateConfiguration()
    {
        if (string.IsNullOrEmpty(_configuration.AzureAIEndpoint))
        {
            throw new InvalidOperationException(
                "AZURE_AI_ENDPOINT is required when AGENT_MOCK_MODE is false");
        }
        
        if (string.IsNullOrEmpty(_configuration.AzureAIAgentId))
        {
            throw new InvalidOperationException(
                "AZURE_AI_AGENT_ID is required when AGENT_MOCK_MODE is false");
        }
    }

    public void Dispose()
    {
        // Cleanup if needed
        _threadCache.Clear();
    }
}
```

## Step 3: Update Program.cs Service Registration

The service registration in `Program.cs` already handles this correctly:

```csharp
var mockMode = builder.Configuration.GetValue<bool>("AGENT_MOCK_MODE", true);
if (mockMode)
{
    builder.Services.AddScoped<IAgentService, MockAgentService>();
}
else
{
    builder.Services.AddScoped<IAgentService, AzureAgentService>();
}
```

## Step 4: Configure Environment Variables

Set these environment variables:

```powershell
$env:AGENT_MOCK_MODE = "false"
$env:AZURE_AI_ENDPOINT = "https://your-project.openai.azure.com/"
$env:AZURE_AI_AGENT_ID = "asst_xxxxxxxxxxxxx"
$env:AZURE_AI_MODEL_ID = "gpt-4o"

# Optional: For service principal authentication
$env:AZURE_TENANT_ID = "your-tenant-id"
$env:AZURE_CLIENT_ID = "your-client-id"
$env:AZURE_CLIENT_SECRET = "your-client-secret"
```

## Step 5: Authentication Options

### Option 1: Azure CLI (Development)
```powershell
az login
# The app will use your Azure CLI credentials
```

### Option 2: Service Principal (Production)
```powershell
$env:AZURE_TENANT_ID = "..."
$env:AZURE_CLIENT_ID = "..."
$env:AZURE_CLIENT_SECRET = "..."
```

### Option 3: Managed Identity (Azure Deployment)
When deployed to Azure (App Service, Container Apps, etc.), the app will automatically use Managed Identity. No credentials needed!

## Step 6: Test the Integration

```powershell
# Run the app
dotnet run

# In another terminal, test the endpoint
$body = @{
    thread = "user-001"
    message = "Hello from Azure!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5045/api/chat" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

## Additional Features to Consider

### 1. Streaming Responses
For real-time streaming of agent responses, implement streaming support:

```csharp
public async IAsyncEnumerable<string> StreamMessageAsync(
    ChatRequest request,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
{
    var client = _clientLazy.Value;
    var threadId = await GetOrCreateThreadAsync(request.Thread, cancellationToken);
    
    await client.AddMessageAsync(threadId, MessageRole.User, request.Message);
    var agentId = _configuration.AzureAIAgentId!;
    
    await foreach (var update in client.CreateRunStreamingAsync(
        threadId, agentId, cancellationToken: cancellationToken))
    {
        if (update is MessageDeltaUpdate delta)
        {
            yield return delta.Delta.Content;
        }
    }
}
```

### 2. Function Calling
Enable the agent to call custom functions:

```csharp
var tools = new List<ToolDefinition>
{
    new FunctionToolDefinition
    {
        Name = "get_weather",
        Description = "Get weather information",
        Parameters = BinaryData.FromObjectAsJson(new
        {
            type = "object",
            properties = new
            {
                location = new { type = "string" }
            }
        })
    }
};
```

### 3. File Attachments
Support file uploads with messages:

```csharp
var fileId = await client.UploadFileAsync(
    fileStream, 
    FilePurpose.Assistants, 
    cancellationToken);

await client.AddMessageAsync(
    threadId,
    MessageRole.User,
    request.Message,
    fileIds: new[] { fileId },
    cancellationToken: cancellationToken);
```

## Troubleshooting

### Common Issues

1. **Authentication Failed**
   - Ensure you're logged in with `az login`
   - Verify service principal credentials
   - Check Azure RBAC permissions

2. **Agent Not Found**
   - Verify `AZURE_AI_AGENT_ID` is correct
   - Ensure agent exists in the Azure AI Foundry project
   - Check you have access to the project

3. **Slow Responses**
   - Consider implementing timeout configuration
   - Use streaming for better user experience
   - Implement caching for thread mappings

4. **Rate Limiting**
   - Implement retry logic with exponential backoff
   - Monitor quota usage in Azure portal
   - Consider request throttling

## Next Steps

1. Implement error handling and retry logic
2. Add telemetry and monitoring (Application Insights)
3. Implement request caching
4. Add streaming support for real-time responses
5. Deploy to Azure App Service or Container Apps
6. Set up CI/CD pipeline
7. Configure Azure Key Vault for secrets

## References

- [Azure AI Foundry Documentation](https://learn.microsoft.com/azure/ai-foundry/)
- [Persistent Agents API Reference](https://learn.microsoft.com/azure/ai-services/agents/)
- [DefaultAzureCredential](https://learn.microsoft.com/dotnet/api/azure.identity.defaultazurecredential)
- [Microsoft Agent Framework](https://github.com/microsoft/agent-framework)
