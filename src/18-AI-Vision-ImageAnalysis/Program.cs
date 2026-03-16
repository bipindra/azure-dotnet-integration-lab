using Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AIVisionImageAnalysis;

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
                services.Configure<VisionOptions>(configuration.GetSection(VisionOptions.SectionName));

                var options = configuration.GetSection(VisionOptions.SectionName).Get<VisionOptions>() ?? new VisionOptions();
                if (string.IsNullOrWhiteSpace(options.Endpoint))
                {
                    throw new InvalidOperationException(
                        "Vision:Endpoint must be configured. Set it in appsettings.json or environment variable VISION__ENDPOINT");
                }

                var credential = AzureCredentialHelper.CreateCredential();
                var client = new Azure.AI.Vision.ImageAnalysis.ImageAnalysisClient(new Uri(options.Endpoint), credential);
                services.AddSingleton(client);
                services.AddScoped<ImageAnalysisService>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogApplicationStartup("18-AI-Vision-ImageAnalysis", "1.0.0");

        try
        {
            var analysisService = host.Services.GetRequiredService<ImageAnalysisService>();
            var options = host.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<VisionOptions>>().Value;
            logger.LogAzureResourceConnection("Azure AI Vision", options.Endpoint);

            var imageUrl = args.Length > 0 ? args[0] : "https://raw.githubusercontent.com/Azure-Samples/cognitive-services-sample-data-files/master/ComputerVision/Images/landmark.jpg";
            logger.LogInformation("Analyzing image: {Url}", imageUrl);

            var result = await analysisService.AnalyzeFromUrlAsync(imageUrl);
            if (result.Caption != null)
            {
                logger.LogInformation("Caption: {Caption} (confidence: {Confidence})", result.Caption.Text, result.Caption.Confidence);
            }
            if (result.Tags != null && result.Tags.Values.Count > 0)
            {
                var tagStrings = new List<string>();
                foreach (var t in result.Tags.Values)
                    tagStrings.Add($"{t.Name}({t.Confidence:F2})");
                logger.LogInformation("Tags: {Tags}", string.Join(", ", tagStrings));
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
