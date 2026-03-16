using Azure.AI.OpenAI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AIOpenAIEmbeddings;

/// <summary>
/// Service for Azure OpenAI embeddings.
/// </summary>
public class OpenAIEmbeddingsService
{
    private readonly AzureOpenAIClient _client;
    private readonly ILogger<OpenAIEmbeddingsService> _logger;
    private readonly AzureOpenAIOptions _options;

    public OpenAIEmbeddingsService(
        AzureOpenAIClient client,
        IOptions<AzureOpenAIOptions> options,
        ILogger<OpenAIEmbeddingsService> logger)
    {
        _client = client;
        _logger = logger;
        _options = options.Value;
    }

    /// <summary>
    /// Generates embeddings for the given input strings.
    /// </summary>
    public async Task<float[][]> GetEmbeddingsAsync(IReadOnlyList<string> input, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Generating embeddings for {Count} input(s) (deployment: {Deployment})", input.Count, _options.EmbeddingsDeploymentName);

            var embeddingClient = _client.GetEmbeddingClient(_options.EmbeddingsDeploymentName);
            var result = await embeddingClient.GenerateEmbeddingsAsync(input, cancellationToken: cancellationToken);

            var embeddings = new float[result.Value.Count][];
            for (int i = 0; i < result.Value.Count; i++)
            {
                embeddings[i] = result.Value[i].ToFloats().ToArray();
            }

            _logger.LogInformation("Generated {Count} embedding(s), dimension: {Dimension}", embeddings.Length, embeddings.Length > 0 ? embeddings[0].Length : 0);
            return embeddings;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Embeddings generation failed");
            throw;
        }
    }
}
