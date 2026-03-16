namespace AISpeechTTS;

public class SpeechOptions
{
    public const string SectionName = "Speech";

    public string Endpoint { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
}
