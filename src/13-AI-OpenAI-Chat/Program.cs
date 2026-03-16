using Azure.AI.OpenAI;
using Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AIOpenAIChat;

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
                    throw new InvalidOperationException(
                        "AzureOpenAI:Endpoint must be configured. Set it in appsettings.json or environment variable AZUREOPENAI__ENDPOINT");
                }
                if (string.IsNullOrWhiteSpace(options.ChatDeploymentName))
                {
                    throw new InvalidOperationException(
                        "AzureOpenAI:ChatDeploymentName must be configured. Set it in appsettings.json or environment variable AZUREOPENAI__CHATDEPLOYMENTNAME");
                }

                var credential = Common.AzureCredentialHelper.CreateCredential();
                var client = new AzureOpenAIClient(new Uri(options.Endpoint), credential);
                services.AddSingleton(client);
                services.AddScoped<OpenAIChatService>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogApplicationStartup("13-AI-OpenAI-Chat", "1.0.0");

        try
        {
            var chatService = host.Services.GetRequiredService<OpenAIChatService>();
            var options = host.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<AzureOpenAIOptions>>().Value;
            logger.LogAzureResourceConnection("Azure OpenAI", options.Endpoint);

            logger.LogInformation("=== Chat completion (non-streaming) ===");
            var reply = await chatService.GetChatCompletionAsync(
                "Say 'Hello from Azure OpenAI' in one short sentence.",
                systemMessage: "You are a helpful assistant. Keep responses brief.");
            logger.LogInformation("Assistant: {Reply}", reply);
            logger.LogInformation("\n=== Demo complete ===");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Application error occurred");
            Environment.ExitCode = 1;
        }
    }
}
