using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AISearchVector;

class Program
{
    static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                config.AddEnvironmentVariables();
            })
            .ConfigureServices((context, services) =>
            {
                var configuration = context.Configuration;
                services.Configure<AzureSearchOptions>(configuration.GetSection(AzureSearchOptions.SectionName));

                var options = configuration.GetSection(AzureSearchOptions.SectionName).Get<AzureSearchOptions>() ?? new AzureSearchOptions();
                if (string.IsNullOrWhiteSpace(options.Endpoint))
                {
                    throw new InvalidOperationException("AzureAISearch:Endpoint must be configured.");
                }

                var credential = AzureCredentialHelper.CreateCredential();
                var endpoint = new Uri(options.Endpoint);
                var indexClient = new SearchIndexClient(endpoint, credential);
                var searchClient = new SearchClient(endpoint, options.IndexName, credential);
                services.AddSingleton(indexClient);
                services.AddSingleton(searchClient);
                services.AddScoped<VectorSearchService>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogApplicationStartup("15-AI-Search-Vector", "1.0.0");

        try
        {
            var searchService = host.Services.GetRequiredService<VectorSearchService>();
            var opts = host.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<AzureSearchOptions>>().Value;
            logger.LogAzureResourceConnection("Azure AI Search", opts.Endpoint);

            logger.LogInformation("=== Create index ===");
            await searchService.EnsureIndexAsync();

            logger.LogInformation("\n=== Index documents (mock 4-dim vectors) ===");
            var docs = new[]
            {
                new SearchDocument { Id = "1", Title = "First doc", Content = "Hello world", ContentVector = new[] { 0.1f, 0.2f, 0.3f, 0.4f } },
                new SearchDocument { Id = "2", Title = "Second doc", Content = "Azure AI Search", ContentVector = new[] { 0.2f, 0.3f, 0.4f, 0.5f } }
            };
            await searchService.IndexDocumentsAsync(docs);

            await Task.Delay(2000);

            logger.LogInformation("\n=== Vector query (same as doc 1 vector) ===");
            var queryVector = new[] { 0.1f, 0.2f, 0.3f, 0.4f };
            var results = await searchService.VectorSearchAsync(queryVector, k: 2);
            await foreach (var result in results.GetResultsAsync())
            {
                logger.LogInformation("  Score: {Score} | Id: {Id} | Title: {Title}", result.Score, result.Document.Id, result.Document.Title);
            }
            logger.LogInformation("\n=== Demo complete ===");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Application error occurred");
            Environment.ExitCode = 1;
        }
    }
}
