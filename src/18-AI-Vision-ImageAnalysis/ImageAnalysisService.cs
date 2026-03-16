using Azure;
using Azure.AI.Vision.ImageAnalysis;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AIVisionImageAnalysis;

/// <summary>
/// Service for Azure AI Vision Image Analysis (tags, description/caption).
/// </summary>
public class ImageAnalysisService
{
    private readonly ImageAnalysisClient _client;
    private readonly ILogger<ImageAnalysisService> _logger;

    public ImageAnalysisService(
        ImageAnalysisClient client,
        IOptions<VisionOptions> options,
        ILogger<ImageAnalysisService> logger)
    {
        _client = client;
        _logger = logger;
    }

    /// <summary>
    /// Analyzes an image from a URL and returns caption and tags.
    /// </summary>
    public async Task<ImageAnalysisResult> AnalyzeFromUrlAsync(string imageUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Analyzing image from URL");

            var options = new ImageAnalysisOptions();
            var result = await _client.AnalyzeAsync(new Uri(imageUrl), VisualFeatures.Caption | VisualFeatures.Tags, options, cancellationToken);
            return result.Value;
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Image analysis failed");
            throw;
        }
    }
}
