# Research: .NET 8 Backend with Azure AI Foundry Persistent Agents

## Date: February 3, 2026

## Overview
This research document covers the necessary information for building a .NET 8 backend application that integrates with Azure AI Foundry persistent agents using the Microsoft Agent Framework.

## Microsoft Agent Framework

### What is it?
- **Microsoft Agent Framework** is a comprehensive multi-language framework for building, orchestrating, and deploying AI agents
- Supports both .NET and Python for simple chat agents to complex multi-agent workflows
- Library ID: `/microsoft/agent-framework`
- Source Reputation: High
- Available Code Snippets: 1177

### Key Features
1. **Agent Creation and Management**: Create and retrieve agents with Azure AI Agents Provider
2. **Persistent Agents**: Support for server-side persistent agents with state management
3. **Orchestration**: Sequential and multi-agent orchestration capabilities
4. **Azure Integration**: Native integration with Azure AI Foundry services

## Azure AI Foundry Agent Service

### What is Foundry Agent Service?
Azure AI Foundry Agent Service provides a production-ready foundation for deploying intelligent agents in enterprise environments:

- **Visibility into conversations**: Full access to structured conversations
- **Multiple-agent coordination**: Built-in support for agent-to-agent messaging
- **Tool orchestration**: Server-side execution and retry of tool calls
- **Trust and safety**: Integrated content filters
- **Enterprise integration**: BYOS (Bring Your Own Storage), Azure AI Search, virtual network support
- **Observability**: Full traceability with Application Insights integration
- **Identity and policy control**: Built on Microsoft Entra with RBAC

### Core Components of an AI Agent
1. **Model (LLM)**: Powers reasoning and language understanding (GPT-4o, GPT-4, GPT-3.5, Llama)
2. **Instructions**: Define the agent's goals, behavior, and constraints
3. **Tools**: Let the agent retrieve knowledge or take action

### Security Features
- Content filters for safety
- Network isolation via VNets
- Bring-your-own resources (storage, Azure AI Search, Azure Cosmos DB)
- Microsoft Entra identity with RBAC
- Audit logs and conditional access

## .NET SDK for Azure AI Foundry Agents

### Primary SDK Components

#### 1. PersistentAgentsClient
- Used to create and manage server-side persistent agents
- Part of Azure AI Foundry SDK
- Provides administration capabilities (create, delete agents)

```csharp
var persistentAgentsClient = new PersistentAgentsClient(
    endpoint, credential);
    
AIAgent agent = await persistentAgentsClient.CreateAIAgentAsync(
    model,
    name: "AgentName",
    instructions: "Your instructions here",
    description: "Agent description");
```

#### 2. Microsoft.Agents.AI Namespace
- Core abstractions and utilities for building AI agents
- Agent interactions, conversation management, context provision
- Integration with Azure OpenAI

```csharp
using Microsoft.Agents.AI;

var agent = new AzureOpenAIClient(new Uri(endpoint), credential)
    .GetOpenAIResponseClient(deploymentName)
    .AsAIAgent(name: "AgentName", instructions: "Instructions");
```

### Thread Management
- Agents work with **threads** (conversation sessions)
- Each thread maintains conversation history
- Thread ID is used to continue conversations

### Latest NuGet Packages (as of Feb 2026)
Based on the Microsoft Agent Framework, the key packages are:
- **Microsoft.Agents.AI** - Core agent abstractions
- **Azure.AI.Projects** - Azure AI Foundry project client (includes PersistentAgentsClient)
- **Azure.AI.OpenAI** - Azure OpenAI integration
- **Azure.Identity** - Authentication (AzureCliCredential, DefaultAzureCredential)

## Implementation Approach

### For Now (Mock Implementation)
1. Accept POST requests with thread ID and message
2. Mock the agent response
3. Return response in the same format
4. Read configuration from environment variables

### For Production (Future)
1. Initialize PersistentAgentsClient with Azure AI endpoint and credentials
2. Get/create agent by ID or name
3. Create or retrieve thread by thread ID
4. Add user message to thread
5. Run the agent on the thread
6. Stream or get the response
7. Return the agent's response

## Environment Variables Needed

### Mock Phase
- `AGENT_MOCK_MODE`: Set to "true" for mocking
- `MOCK_RESPONSE_DELAY_MS`: Delay in milliseconds for mock responses

### Production Phase
- `AZURE_AI_ENDPOINT`: Azure AI Foundry endpoint URL
- `AZURE_AI_AGENT_ID`: The persistent agent ID
- `AZURE_AI_MODEL_ID`: Model deployment name (e.g., "gpt-4o")
- `AZURE_CLIENT_ID`: Azure AD client ID (if using service principal)
- `AZURE_CLIENT_SECRET`: Azure AD client secret (if using service principal)
- `AZURE_TENANT_ID`: Azure AD tenant ID (if using service principal)

Note: Can use `DefaultAzureCredential` which supports multiple authentication methods including:
- Azure CLI (`az login`)
- Managed Identity (when deployed to Azure)
- Environment variables (service principal)

## API Design

### Request Format
```json
{
  "thread": "thread-12345",
  "message": "Hello, how are you?"
}
```

### Response Format
```json
{
  "thread": "thread-12345",
  "message": "I'm doing well, thank you! How can I assist you today?"
}
```

## Technology Stack
- **.NET 8 LTS**: Long-term support version
- **ASP.NET Core Web API**: For REST endpoints
- **Microsoft Agent Framework**: Agent orchestration
- **Azure.AI.Projects**: For persistent agents
- **Azure.Identity**: Authentication

## Best Practices
1. **Use singleton pattern** for PersistentAgentsClient (reuse connection)
2. **Implement proper error handling** with retry logic for transient failures
3. **Use async/await** throughout for better throughput
4. **Log diagnostic information** for monitoring and debugging
5. **Configure CORS** if needed for web clients
6. **Use health checks** for monitoring
7. **Implement proper configuration management** with options pattern

## References
- Microsoft Agent Framework: https://github.com/microsoft/agent-framework
- Azure AI Foundry Documentation: https://learn.microsoft.com/azure/ai-foundry/
- Agent Service Overview: https://learn.microsoft.com/azure/ai-services/agents/overview
- Agent Service Quickstart: https://learn.microsoft.com/azure/ai-services/agents/quickstart
