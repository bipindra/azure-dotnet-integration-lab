namespace AISearchVector;

public class AzureSearchOptions
{
    public const string SectionName = "AzureAISearch";

    public string Endpoint { get; set; } = string.Empty;
    public string IndexName { get; set; } = "demo-vector-index";
}
