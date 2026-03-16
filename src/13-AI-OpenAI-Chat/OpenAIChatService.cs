using Azure.AI.OpenAI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI.Chat;

namespace AIOpenAIChat;

/// <summary>
/// Service for Azure OpenAI chat completions.
/// </summary>
public class OpenAIChatService
{
    private readonly AzureOpenAIClient _client;
    private readonly ILogger<OpenAIChatService> _logger;
    private readonly AzureOpenAIOptions _options;

    public OpenAIChatService(
        AzureOpenAIClient client,
        IOptions<AzureOpenAIOptions> options,
        ILogger<OpenAIChatService> logger)
    {
        _client = client;
        _logger = logger;
        _options = options.Value;
    }

    /// <summary>
    /// Sends a single user message and returns the assistant reply (non-streaming).
    /// </summary>
    public async Task<string> GetChatCompletionAsync(string userMessage, string? systemMessage = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Sending chat completion request (deployment: {Deployment})", _options.ChatDeploymentName);

            var chatClient = _client.GetChatClient(_options.ChatDeploymentName);

            var messages = new List<ChatMessage>();
            if (!string.IsNullOrEmpty(systemMessage))
            {
                messages.Add(new SystemChatMessage(systemMessage));
            }
            messages.Add(new UserChatMessage(userMessage));

            var completion = await chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);

            var content = completion.Value.Content.FirstOrDefault();
            var text = content?.Text ?? string.Empty;

            _logger.LogInformation("Received response ({Length} chars)", text.Length);
            return text;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chat completion failed");
            throw;
        }
    }
}
