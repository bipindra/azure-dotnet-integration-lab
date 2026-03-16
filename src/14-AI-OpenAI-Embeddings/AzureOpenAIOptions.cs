namespace AIOpenAIEmbeddings;

/// <summary>
/// Configuration options for Azure OpenAI (Embeddings).
/// </summary>
public class AzureOpenAIOptions
{
    public const string SectionName = "AzureOpenAI";

    public string Endpoint { get; set; } = string.Empty;
    public string EmbeddingsDeploymentName { get; set; } = string.Empty;
}
