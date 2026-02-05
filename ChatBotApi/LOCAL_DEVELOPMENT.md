# Local Development Configuration Guide

## appsettings.Development.json

The `appsettings.Development.json` file now contains all configuration parameters for convenient local development.

### Configuration Structure

```json
{
  "Agent": {
    "MockMode": true,
    "MockResponseDelayMs": 500,
    "AzureAIEndpoint": "",
    "AzureAIAgentId": "",
    "AzureAIModelId": "",
    "AzureTenantId": "",
    "AzureClientId": "",
    "AzureClientSecret": ""
  }
}
```

### Usage

#### Option 1: Edit appsettings.Development.json (Recommended for Local Dev)

Simply update the values in `appsettings.Development.json`:

**For Mock Mode (default):**
```json
{
  "Agent": {
    "MockMode": true,
    "MockResponseDelayMs": 500
  }
}
```

**For Azure AI Foundry Mode:**
```json
{
  "Agent": {
    "MockMode": false,
    "AzureAIEndpoint": "https://your-project.azureai.azure.com",
    "AzureAIAgentId": "asst_xxxxxxxxxxxxx",
    "AzureAIModelId": "gpt-4o"
  }
}
```

#### Option 2: Environment Variables (Override appsettings)

Environment variables take precedence over appsettings values:

```powershell
$env:AGENT_MOCK_MODE = "false"
$env:AZURE_AI_ENDPOINT = "https://your-project.azureai.azure.com"
$env:AZURE_AI_AGENT_ID = "asst_xxxxxxxxxxxxx"
```

### Configuration Priority

The application loads configuration in this order (later sources override earlier):
1. **appsettings.json** (base configuration)
2. **appsettings.Development.json** (development overrides)
3. **Environment Variables** (highest priority)

### Parameters Reference

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `MockMode` | bool | `true` | Enable mock responses for testing |
| `MockResponseDelayMs` | int | `500` | Simulated delay for mock responses (ms) |
| `AzureAIEndpoint` | string | - | Azure AI Foundry project endpoint URL |
| `AzureAIAgentId` | string | - | Persistent agent identifier |
| `AzureAIModelId` | string | - | Model deployment name (optional) |
| `AzureTenantId` | string | - | Azure AD tenant ID (for service principal) |
| `AzureClientId` | string | - | Azure AD client ID (for service principal) |
| `AzureClientSecret` | string | - | Azure AD client secret (for service principal) |

### Quick Start Examples

#### Example 1: Mock Mode with Custom Delay
```json
{
  "Agent": {
    "MockMode": true,
    "MockResponseDelayMs": 1000
  }
}
```

#### Example 2: Azure Mode with Azure CLI Authentication
```json
{
  "Agent": {
    "MockMode": false,
    "AzureAIEndpoint": "https://my-project.azureai.azure.com",
    "AzureAIAgentId": "asst_abc123xyz"
  }
}
```
Make sure to run `az login` first!

#### Example 3: Azure Mode with Service Principal
```json
{
  "Agent": {
    "MockMode": false,
    "AzureAIEndpoint": "https://my-project.azureai.azure.com",
    "AzureAIAgentId": "asst_abc123xyz",
    "AzureTenantId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "AzureClientId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "AzureClientSecret": "your-client-secret"
  }
}
```

### Tips

1. **Never commit secrets** - Add sensitive values to User Secrets or environment variables
2. **Use .gitignore** - The project already ignores `appsettings.Development.json` changes
3. **Quick toggle** - Just change `MockMode` between `true` and `false` to switch modes
4. **Logging** - Set `"ChatBotApi": "Debug"` in Logging section for detailed logs

### Running the Application

Simply run:
```powershell
dotnet run
```

The app will automatically load your settings from `appsettings.Development.json`!

### User Secrets (Alternative)

For sensitive data, you can also use .NET User Secrets:

```powershell
# Initialize user secrets
dotnet user-secrets init

# Set Azure configuration
dotnet user-secrets set "Agent:AzureAIEndpoint" "https://your-endpoint"
dotnet user-secrets set "Agent:AzureAIAgentId" "asst_xxxxx"
dotnet user-secrets set "Agent:AzureClientSecret" "your-secret"
```

User Secrets take precedence over appsettings but are overridden by environment variables.
