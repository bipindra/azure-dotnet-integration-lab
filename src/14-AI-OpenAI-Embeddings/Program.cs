using Azure.AI.OpenAI;
using Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AIOpenAIEmbeddings;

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
                services.Configure<AzureOpenAIOptions>(configuration.GetSection(AzureOpenAIOptions.SectionName));

                var options = configuration.GetSection(AzureOpenAIOptions.SectionName).Get<AzureOpenAIOptions>() ?? new AzureOpenAIOptions();
                if (string.IsNullOrWhiteSpace(options.Endpoint))
                {
                    throw new InvalidOperationException("AzureOpenAI:Endpoint must be configured.");
                }
                if (string.IsNullOrWhiteSpace(options.EmbeddingsDeploymentName))
                {
                    throw new InvalidOperationException("AzureOpenAI:EmbeddingsDeploymentName must be configured.");
                }

                var credential = AzureCredentialHelper.CreateCredential();
                var client = new AzureOpenAIClient(new Uri(options.Endpoint), credential);
                services.AddSingleton(client);
                services.AddScoped<OpenAIEmbeddingsService>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogApplicationStartup("14-AI-OpenAI-Embeddings", "1.0.0");

        try
        {
            var embeddingsService = host.Services.GetRequiredService<OpenAIEmbeddingsService>();
            var options = host.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<AzureOpenAIOptions>>().Value;
            logger.LogAzureResourceConnection("Azure OpenAI", options.Endpoint);

            logger.LogInformation("=== Generate embeddings ===");
            var inputs = new[] { "Hello world", "Azure OpenAI embeddings" };
            var embeddings = await embeddingsService.GetEmbeddingsAsync(inputs);
            logger.LogInformation("Dimension: {Dim}, First vector sample (first 5): [{Sample}]",
                embeddings[0].Length,
                string.Join(", ", embeddings[0].Take(5).Select(f => f.ToString("F4"))));
            logger.LogInformation("\n=== Demo complete ===");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Application error occurred");
            Environment.ExitCode = 1;
        }
    }
}
