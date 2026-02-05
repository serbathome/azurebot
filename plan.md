# Implementation Plan: .NET 8 Backend for Azure AI Foundry Agents

## Date: February 3, 2026

## Project Goal
Create a .NET 8 LTS backend application that:
1. Accepts POST requests to `/api/chat` with JSON payload: `{"thread": "<thread_id>", "message": "<message_text>"}`
2. Communicates with a persistent agent in Azure AI Foundry
3. Returns response as JSON: `{"thread": "<thread_id>", "message": "<message_text>"}`
4. Reads all configuration from environment variables
5. Initially uses mocked responses for testing

## Implementation Phases

### Phase 1: Project Setup and Structure
**Tasks:**
1. Create .NET 8 Web API project
   - Use `dotnet new webapi` template
   - Configure for minimal API or controllers (prefer controllers for clarity)
   - Target .NET 8 LTS

2. Add NuGet packages
   - `Microsoft.AspNetCore.OpenApi` (for Swagger/OpenAPI)
   - `Swashbuckle.AspNetCore` (for API documentation)
   - Initial setup without AI packages (add later)

3. Configure project structure
   ```
   /ChatBot
   ├── Controllers/
   │   └── ChatController.cs
   ├── Models/
   │   ├── ChatRequest.cs
   │   └── ChatResponse.cs
   ├── Services/
   │   ├── IAgentService.cs
   │   ├── MockAgentService.cs
   │   └── AzureAgentService.cs
   ├── Configuration/
   │   └── AgentConfiguration.cs
   ├── Program.cs
   ├── appsettings.json
   └── appsettings.Development.json
   ```

### Phase 2: Core Models and DTOs
**Tasks:**
1. Create `ChatRequest.cs`
   - Properties: `Thread` (string), `Message` (string)
   - Add validation attributes (Required, etc.)

2. Create `ChatResponse.cs`
   - Properties: `Thread` (string), `Message` (string)

3. Add model validation
   - Use data annotations
   - Configure API behavior for validation errors

### Phase 3: Configuration Management
**Tasks:**
1. Create `AgentConfiguration.cs` class
   - Properties for all environment variables
   - Use Options pattern (`IOptions<AgentConfiguration>`)

2. Define environment variables:
   ```
   # Mock Mode
   AGENT_MOCK_MODE=true
   MOCK_RESPONSE_DELAY_MS=500
   
   # Azure AI Configuration (for production)
   AZURE_AI_ENDPOINT=https://your-endpoint.openai.azure.com/
   AZURE_AI_AGENT_ID=agent-12345
   AZURE_AI_MODEL_ID=gpt-4o
   AZURE_TENANT_ID=your-tenant-id
   AZURE_CLIENT_ID=your-client-id
   AZURE_CLIENT_SECRET=your-secret
   ```

3. Register configuration in `Program.cs`
   - Bind to environment variables
   - Validate required settings

### Phase 4: Mock Service Implementation
**Tasks:**
1. Create `IAgentService.cs` interface
   ```csharp
   Task<ChatResponse> SendMessageAsync(ChatRequest request, CancellationToken cancellationToken);
   ```

2. Implement `MockAgentService.cs`
   - Simulate delay (configurable via `MOCK_RESPONSE_DELAY_MS`)
   - Return predefined responses
   - Echo the thread ID from request
   - Generate mock response based on message content

3. Register service in DI container
   - Use conditional registration based on `AGENT_MOCK_MODE`

### Phase 5: API Controller
**Tasks:**
1. Create `ChatController.cs`
   - Inherit from `ControllerBase`
   - Add route attribute: `[Route("api/[controller]")]`

2. Implement POST endpoint
   - Route: `POST /api/chat`
   - Accept `ChatRequest` from body
   - Call `IAgentService.SendMessageAsync()`
   - Return `ChatResponse`
   - Add proper HTTP status codes (200, 400, 500)

3. Add error handling
   - Try-catch blocks
   - Return appropriate error responses
   - Log errors

### Phase 6: Logging and Monitoring
**Tasks:**
1. Configure structured logging
   - Use built-in `ILogger<T>`
   - Log request/response details
   - Log errors with stack traces

2. Add health check endpoint
   - `/health` endpoint
   - Check service availability

### Phase 7: Azure AI Agent Integration (Preparatory)
**Tasks:**
1. Add NuGet packages for Azure AI
   ```
   Azure.AI.Projects
   Azure.AI.OpenAI
   Azure.Identity
   Microsoft.Agents.AI
   ```

2. Implement `AzureAgentService.cs`
   - Use `PersistentAgentsClient` from Azure.AI.Projects
   - Implement authentication with `DefaultAzureCredential`
   - Create method to get/create threads
   - Implement message sending and response retrieval
   - Handle errors and retries

3. Update service registration
   - Register `AzureAgentService` when `AGENT_MOCK_MODE=false`
   - Use singleton pattern for client instances

### Phase 8: Testing and Documentation
**Tasks:**
1. Configure Swagger/OpenAPI
   - Enable in development mode
   - Add XML comments for documentation
   - Test endpoints via Swagger UI

2. Create `.env.example` file
   - Document all required environment variables
   - Provide example values

3. Update README.md
   - Document API endpoints
   - Provide setup instructions
   - Include example requests/responses

### Phase 9: Deployment Preparation
**Tasks:**
1. Add Docker support (optional)
   - Create `Dockerfile`
   - Configure for .NET 8 runtime

2. Configure CORS (if needed)
   - Add CORS policy
   - Configure allowed origins

3. Add production configurations
   - Configure HTTPS
   - Set up production logging
   - Configure rate limiting (if needed)

## Implementation Order
1. ✅ Research (completed)
2. ✅ Create research.md (completed)
3. ✅ Create plan.md (in progress)
4. ⏳ Phase 1: Project Setup
5. ⏳ Phase 2: Core Models
6. ⏳ Phase 3: Configuration
7. ⏳ Phase 4: Mock Service
8. ⏳ Phase 5: API Controller
9. ⏳ Phase 6: Logging
10. ⏳ Phase 7: Azure Integration (skeleton for future)
11. ⏳ Phase 8: Testing and Documentation

## Success Criteria
- [x] Research completed
- [x] Plan documented
- [ ] .NET 8 Web API project running
- [ ] POST /api/chat endpoint accepting correct JSON format
- [ ] Mock responses working with configurable delay
- [ ] All configuration from environment variables
- [ ] Proper error handling and logging
- [ ] API documentation via Swagger
- [ ] Code structure ready for Azure AI integration

## Next Steps After Completion
1. Deploy persistent agent in Azure AI Foundry
2. Switch `AGENT_MOCK_MODE` to `false`
3. Configure Azure credentials
4. Test with real agent
5. Deploy to Azure App Service or Container Apps
6. Set up monitoring and alerts
