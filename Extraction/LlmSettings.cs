namespace CvToJson.Extraction;

public class LlmSettings
{
    public string Provider { get; set; } = "";
    public string Model { get; set; } = "";
    public string Endpoint { get; set; } = "";
    public string ApiKey { get; set; } = "";
    public int ContextSize { get; set; } = 16384;
    public int TimeoutMinutes { get; set; } = 15;
}