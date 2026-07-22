namespace ChatBotApi.Configuration;

public class AgentConfiguration
{
    public bool MockMode { get; set; } = true;
    public int MockResponseDelayMs { get; set; } = 500;
    public string? AzureAIProjectEndpoint { get; set; }
    public string? AgentName { get; set; }
    public string? AgentVersion { get; set; }
    public string? AzureAIModelId { get; set; }
}
