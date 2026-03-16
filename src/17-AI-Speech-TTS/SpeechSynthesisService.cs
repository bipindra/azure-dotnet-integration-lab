using Azure.Core;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AISpeechTTS;

/// <summary>
/// Service for Azure AI Speech text-to-speech synthesis.
/// </summary>
public class SpeechSynthesisService
{
    private readonly SpeechOptions _options;
    private readonly ILogger<SpeechSynthesisService> _logger;
    private readonly TokenCredential _credential;

    public SpeechSynthesisService(
        IOptions<SpeechOptions> options,
        ILogger<SpeechSynthesisService> logger,
        TokenCredential credential)
    {
        _options = options.Value;
        _logger = logger;
        _credential = credential;
    }

    /// <summary>
    /// Synthesizes the given text to an audio file (e.g. output.wav).
    /// </summary>
    public async Task SynthesizeToFileAsync(string text, string outputFilePath, CancellationToken cancellationToken = default)
    {
        var tokenRequestContext = new TokenRequestContext(new[] { "https://cognitiveservices.azure.com/.default" });
        var token = await _credential.GetTokenAsync(tokenRequestContext, cancellationToken);

        var config = SpeechConfig.FromAuthorizationToken(token.Token, _options.Region);
        config.SpeechSynthesisVoiceName = "en-US-JennyNeural";

        using var fileOutput = AudioConfig.FromWavFileOutput(outputFilePath);
        using var synthesizer = new SpeechSynthesizer(config, fileOutput);

        _logger.LogInformation("Synthesizing to {Path}", outputFilePath);
        var result = await synthesizer.SpeakTextAsync(text);
        if (result.Reason == ResultReason.SynthesizingAudioCompleted)
        {
            _logger.LogInformation("Synthesized successfully to {Path}", outputFilePath);
        }
        else
        {
            _logger.LogWarning("Synthesis ended with reason: {Reason}", result.Reason);
        }
    }
}
