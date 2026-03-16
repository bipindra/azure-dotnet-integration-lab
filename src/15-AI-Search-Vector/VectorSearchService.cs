using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Azure.Search.Documents.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AISearchVector;

/// <summary>
/// Service for Azure AI Search vector operations.
/// </summary>
public class VectorSearchService
{
    private readonly SearchIndexClient _indexClient;
    private readonly SearchClient _searchClient;
    private readonly ILogger<VectorSearchService> _logger;
    private readonly AzureSearchOptions _options;

    public VectorSearchService(
        SearchIndexClient indexClient,
        SearchClient searchClient,
        IOptions<AzureSearchOptions> options,
        ILogger<VectorSearchService> logger)
    {
        _indexClient = indexClient;
        _searchClient = searchClient;
        _logger = logger;
        _options = options.Value;
    }

    /// <summary>
    /// Creates the vector index if it does not exist.
    /// </summary>
    public async Task EnsureIndexAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Ensuring index '{IndexName}' exists", _options.IndexName);

            var index = new SearchIndex(_options.IndexName)
            {
                Fields =
                {
                    new SimpleField("id", SearchFieldDataType.String) { IsKey = true },
                    new SearchableField("title") { AnalyzerName = "en.microsoft" },
                    new SearchableField("content") { AnalyzerName = "en.microsoft" },
                    new SearchField("contentVector", SearchFieldDataType.Collection(SearchFieldDataType.Single))
                    {
                        VectorSearchDimensions = 4,
                        VectorSearchProfileName = "default-vector-profile"
                    }
                },
                VectorSearch = new VectorSearch
                {
                    Profiles =
                    {
                        new VectorSearchProfile("default-vector-profile", "default-algorithm")
                    },
                    Algorithms =
                    {
                        new HnswAlgorithmConfiguration("default-algorithm")
                        {
                            Parameters = new HnswParameters { Metric = VectorSearchAlgorithmMetric.Cosine }
                        }
                    }
                }
            };

            await _indexClient.CreateOrUpdateIndexAsync(index, cancellationToken: cancellationToken);
            _logger.LogInformation("Index '{IndexName}' ready", _options.IndexName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create index");
            throw;
        }
    }

    /// <summary>
    /// Indexes documents with vector fields (mock 4-dim vectors for demo).
    /// </summary>
    public async Task IndexDocumentsAsync(IEnumerable<SearchDocument> documents, CancellationToken cancellationToken = default)
    {
        try
        {
            var batch = documents.Select(d => IndexDocumentsAction.Upload(d)).ToArray();
            var response = await _searchClient.IndexDocumentsAsync(IndexDocumentsBatch.Create(batch), cancellationToken: cancellationToken);
            _logger.LogInformation("Indexed {Count} documents", batch.Length);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Indexing failed");
            throw;
        }
    }

    /// <summary>
    /// Runs a vector search query and returns the top results.
    /// </summary>
    public async Task<SearchResults<SearchDocument>> VectorSearchAsync(IReadOnlyList<float> queryVector, int k = 2, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Running vector search (k={K})", k);

            var searchOptions = new Azure.Search.Documents.SearchOptions
            {
                Size = k
            };
            searchOptions.VectorSearch.Queries.Add(new VectorizedQuery(queryVector.ToArray()) { KNearestNeighborsCount = k, Fields = { "contentVector" } });

            var results = await _searchClient.SearchAsync<SearchDocument>(null, searchOptions, cancellationToken);
            return results.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Vector search failed");
            throw;
        }
    }
}
