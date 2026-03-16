using Azure.Core;
using Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AISpeechTTS;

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
                services.Configure<SpeechOptions>(configuration.GetSection(SpeechOptions.SectionName));

                var options = configuration.GetSection(SpeechOptions.SectionName).Get<SpeechOptions>() ?? new SpeechOptions();
                if (string.IsNullOrWhiteSpace(options.Endpoint))
                {
                    throw new InvalidOperationException(
                        "Speech:Endpoint must be configured. Set it in appsettings.json or environment variable SPEECH__ENDPOINT");
                }
                if (string.IsNullOrWhiteSpace(options.Region))
                {
                    throw new InvalidOperationException(
                        "Speech:Region must be configured. Set it in appsettings.json or environment variable SPEECH__REGION");
                }

                var credential = AzureCredentialHelper.CreateCredential();
                services.AddSingleton<Azure.Core.TokenCredential>(credential);
                services.AddScoped<SpeechSynthesisService>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogApplicationStartup("17-AI-Speech-TTS", "1.0.0");

        try
        {
            var speechService = host.Services.GetRequiredService<SpeechSynthesisService>();
            var options = host.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<SpeechOptions>>().Value;
            logger.LogAzureResourceConnection("Azure AI Speech", options.Endpoint);

            const string outputPath = "output.wav";
            await speechService.SynthesizeToFileAsync("Hello from Azure AI Speech. This is a text to speech sample.", outputPath);
            logger.LogInformation("Synthesized to {Path}. Demo complete.", outputPath);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Application error occurred");
            Environment.ExitCode = 1;
        }
    }
}
