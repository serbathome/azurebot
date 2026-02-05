namespace ChatBotApi.Configuration;

/// <summary>
/// Configuration settings for the Azure AI Agent integration.
/// </summary>
public class AgentConfiguration
{
    public const string SectionName = "Agent";

    /// <summary>
    /// Indicates whether to use mock mode instead of connecting to Azure AI.
    /// </summary>
    public bool MockMode { get; set; } = true;

    /// <summary>
    /// Delay in milliseconds for mock responses (for testing purposes).
    /// </summary>
    public int MockResponseDelayMs { get; set; } = 500;

    /// <summary>
    /// Azure AI Foundry project endpoint URL.
    /// Example: https://your-project.services.ai.azure.com/api/projects/proj-default
    /// </summary>
    public string? AzureAIProjectEndpoint { get; set; }

    /// <summary>
    /// The agent name in Azure AI Foundry.
    /// </summary>
    public string? AgentName { get; set; }

    /// <summary>
    /// The model deployment ID/name.
    /// Example: gpt-4o
    /// </summary>
    public string? AzureAIModelId { get; set; }
}
