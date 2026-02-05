# ChatBot API

A .NET 8 LTS Web API that integrates with Azure AI Foundry persistent agents using the Microsoft Agent Framework.

## Features

- ✅ RESTful API endpoint for chat interactions
- ✅ Mock mode for testing without Azure connection
- ✅ Configuration via environment variables
- ✅ Swagger/OpenAPI documentation
- ✅ Structured logging
- ✅ Health check endpoint
- 🔄 Azure AI Foundry integration (ready for implementation)

## API Endpoints

### POST /api/chat
Send a message to the agent and receive a response.

**Request Body:**
```json
{
  "thread": "thread-12345",
  "message": "Hello, how are you?"
}
```

**Response:**
```json
{
  "thread": "thread-12345",
  "message": "I'm doing well, thank you! How can I assist you today?"
}
```

### GET /api/chat/health
Check the health status of the API.

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2026-02-03T10:30:00Z"
}
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (Optional) Azure AI Foundry account with a deployed persistent agent

### Installation

1. Clone the repository:
```bash
cd c:\Users\sbiryukov\sources\ChatBot\ChatBotApi
```

2. Set environment variables:
```bash
# For Windows PowerShell
$env:AGENT_MOCK_MODE="true"
$env:MOCK_RESPONSE_DELAY_MS="500"
```

Or create a `.env` file from the example:
```bash
cp .env.example .env
# Edit .env with your values
```

3. Build the project:
```bash
dotnet build
```

4. Run the application:
```bash
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7xxx`
- HTTP: `http://localhost:5xxx`
- Swagger UI: `https://localhost:7xxx/` (in development mode)

## Configuration

All configuration is done via environment variables:

| Variable | Required | Default | Description |
|----------|----------|---------|-------------|
| `AGENT_MOCK_MODE` | No | `true` | Use mock responses instead of Azure AI |
| `MOCK_RESPONSE_DELAY_MS` | No | `500` | Delay in milliseconds for mock responses |
| `AZURE_AI_ENDPOINT` | Yes* | - | Azure AI Foundry endpoint URL |
| `AZURE_AI_AGENT_ID` | Yes* | - | Persistent agent ID |
| `AZURE_AI_MODEL_ID` | Yes* | - | Model deployment name (e.g., gpt-4o) |
| `AZURE_TENANT_ID` | No | - | Azure AD tenant ID (for service principal) |
| `AZURE_CLIENT_ID` | No | - | Azure AD client ID (for service principal) |
| `AZURE_CLIENT_SECRET` | No | - | Azure AD client secret (for service principal) |

*Required only when `AGENT_MOCK_MODE=false`

## Usage Examples

### Using curl

```bash
# Send a chat message
curl -X POST https://localhost:7xxx/api/chat \
  -H "Content-Type: application/json" \
  -d "{\"thread\":\"thread-001\",\"message\":\"Hello!\"}"

# Check health
curl https://localhost:7xxx/api/chat/health
```

### Using PowerShell

```powershell
# Send a chat message
$body = @{
    thread = "thread-001"
    message = "Hello!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7xxx/api/chat" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

## Development

### Project Structure

```
ChatBotApi/
├── Configuration/
│   └── AgentConfiguration.cs      # Configuration model
├── Controllers/
│   └── ChatController.cs          # API endpoints
├── Models/
│   ├── ChatRequest.cs             # Request DTO
│   └── ChatResponse.cs            # Response DTO
├── Services/
│   ├── IAgentService.cs           # Service interface
│   ├── MockAgentService.cs        # Mock implementation
│   └── AzureAgentService.cs       # Azure implementation (TODO)
├── Program.cs                     # Application entry point
└── appsettings.json              # Base configuration
```

### Running Tests

The mock service allows you to test the API without Azure:

```bash
# Set mock mode
$env:AGENT_MOCK_MODE="true"
$env:MOCK_RESPONSE_DELAY_MS="1000"

# Run the app
dotnet run
```

### Switching to Azure AI Foundry

1. Deploy your persistent agent in Azure AI Foundry
2. Get your endpoint URL and agent ID
3. Set environment variables:
```bash
$env:AGENT_MOCK_MODE="false"
$env:AZURE_AI_ENDPOINT="https://your-endpoint.openai.azure.com/"
$env:AZURE_AI_AGENT_ID="your-agent-id"
$env:AZURE_AI_MODEL_ID="gpt-4o"
```
4. Implement the Azure integration in `AzureAgentService.cs`

## Azure Integration (TODO)

The `AzureAgentService` class is prepared but not yet implemented. To complete the integration:

1. Add NuGet packages:
```bash
dotnet add package Azure.AI.Projects
dotnet add package Azure.AI.OpenAI
dotnet add package Azure.Identity
dotnet add package Microsoft.Agents.AI
```

2. Implement the service methods in `AzureAgentService.cs`
3. Test with your Azure AI Foundry agent

## Logging

The application uses structured logging with:
- Console output in development
- Configurable log levels
- Request/response tracking
- Error logging with details

## License

This project is licensed under the MIT License.

## Resources

- [Azure AI Foundry Documentation](https://learn.microsoft.com/azure/ai-foundry/)
- [Microsoft Agent Framework](https://github.com/microsoft/agent-framework)
- [.NET 8 Documentation](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-8)
