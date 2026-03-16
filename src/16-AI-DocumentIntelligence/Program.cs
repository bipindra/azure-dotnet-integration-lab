using Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AIDocumentIntelligence;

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
                services.Configure<DocumentIntelligenceOptions>(configuration.GetSection(DocumentIntelligenceOptions.SectionName));

                var options = configuration.GetSection(DocumentIntelligenceOptions.SectionName).Get<DocumentIntelligenceOptions>() ?? new DocumentIntelligenceOptions();
                if (string.IsNullOrWhiteSpace(options.Endpoint))
                {
                    throw new InvalidOperationException(
                        "DocumentIntelligence:Endpoint must be configured. Set it in appsettings.json or environment variable DOCUMENTINTELLIGENCE__ENDPOINT");
                }

                var credential = AzureCredentialHelper.CreateCredential();
                var client = new Azure.AI.DocumentIntelligence.DocumentIntelligenceClient(new Uri(options.Endpoint), credential);
                services.AddSingleton(client);
                services.AddScoped<DocumentIntelligenceService>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogApplicationStartup("16-AI-DocumentIntelligence", "1.0.0");

        try
        {
            var docService = host.Services.GetRequiredService<DocumentIntelligenceService>();
            var options = host.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<DocumentIntelligenceOptions>>().Value;
            logger.LogAzureResourceConnection("Document Intelligence", options.Endpoint);

            // Use a sample public document URL for smoke test (e.g. a simple PDF or image)
            var sampleUrl = args.Length > 0 ? args[0] : "https://raw.githubusercontent.com/Azure/azure-sdk-for-net/main/sdk/formrecognizer/Azure.AI.FormRecognizer/assets/contoso-all-in-one.jpg";
            logger.LogInformation("Analyzing document from URL: {Url}", sampleUrl);

            var text = await docService.AnalyzeDocumentFromUrlAsync(sampleUrl, "prebuilt-read");
            var preview = text.Length > 500 ? text.AsSpan(0, 500).ToString() + "..." : text;
            logger.LogInformation("Extracted text (first 500 chars): {Preview}", preview);
            logger.LogInformation("\n=== Demo complete ===");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Application error occurred");
            Environment.ExitCode = 1;
        }
    }
}
