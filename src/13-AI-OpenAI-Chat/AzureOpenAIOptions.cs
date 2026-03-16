namespace AIOpenAIChat;

/// <summary>
/// Configuration options for Azure OpenAI (Chat).
/// </summary>
public class AzureOpenAIOptions
{
    public const string SectionName = "AzureOpenAI";

    /// <summary>
    /// The Azure OpenAI endpoint (e.g., https://oai-ailab-xxxxx.openai.azure.com).
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// The chat model deployment name (e.g., gpt-4o-mini).
    /// </summary>
    public string ChatDeploymentName { get; set; } = string.Empty;
}
