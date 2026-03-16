using Azure;
using Azure.AI.DocumentIntelligence;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AIDocumentIntelligence;

/// <summary>
/// Service for Azure Document Intelligence (prebuilt Read/Layout).
/// </summary>
public class DocumentIntelligenceService
{
    private readonly DocumentIntelligenceClient _client;
    private readonly ILogger<DocumentIntelligenceService> _logger;

    public DocumentIntelligenceService(
        DocumentIntelligenceClient client,
        IOptions<DocumentIntelligenceOptions> options,
        ILogger<DocumentIntelligenceService> logger)
    {
        _client = client;
        _logger = logger;
    }

    /// <summary>
    /// Analyzes a document from a URL using the prebuilt Read model and returns extracted text.
    /// </summary>
    public async Task<string> AnalyzeDocumentFromUrlAsync(string documentUrl, string modelId = "prebuilt-read", CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Analyzing document from URL with model {ModelId}", modelId);

            var operation = await _client.AnalyzeDocumentAsync(WaitUntil.Completed, modelId, new Uri(documentUrl), cancellationToken);
            var result = operation.Value;

            var text = result.Content ?? string.Empty;
            _logger.LogInformation("Extracted {Length} characters", text.Length);
            return text;
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Document analysis failed");
            throw;
        }
    }

    /// <summary>
    /// Analyzes a document from a local file stream using the prebuilt Read model.
    /// </summary>
    public async Task<string> AnalyzeDocumentFromStreamAsync(Stream documentStream, string modelId = "prebuilt-read", CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Analyzing document from stream with model {ModelId}", modelId);

            var bytes = await BinaryData.FromStreamAsync(documentStream, cancellationToken);
            var operation = await _client.AnalyzeDocumentAsync(WaitUntil.Completed, modelId, bytes, cancellationToken);
            var result = operation.Value;

            return result.Content ?? string.Empty;
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Document analysis failed");
            throw;
        }
    }
}
