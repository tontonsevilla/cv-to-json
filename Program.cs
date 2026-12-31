using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using CvToJson.Extraction;
using CvToJson.Services;
using Microsoft.Extensions.Configuration;

Console.OutputEncoding = Encoding.UTF8;

try
{
    var settings = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json")
        .AddEnvironmentVariables()
        .Build()
        .GetSection("Llm")
        .Get<LlmSettings>()
        ?? throw new InvalidOperationException("The 'Llm' settings are missing.");

    var cvText = CvTextReader.Read("../../../CVs/Winston_Sevilla_CV_2026.docx");

    using var chatClient = ChatClientFactory.Create(settings);
    IFactExtractor extractor = new LlmFactExtractor(chatClient);

    Console.WriteLine($"Extracting with {settings.Provider} ({settings.Model}). This can take a few minutes...");

    var extracted = await extractor.ExtractAsync(cvText);

    // Temporary output for checking. Milestone 4 turns this into the final JSON.
    var json = JsonSerializer.Serialize(extracted, new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    });

    if (!Directory.Exists("output"))
        Directory.CreateDirectory("output");

    var outputPath = Path.GetFullPath("output/extraction.json");
    await File.WriteAllTextAsync(outputPath, json);

    Console.WriteLine(json);
    Console.WriteLine($"{extracted.Jobs.Count} jobs and {extracted.Facts.Count} facts saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed: {ex.Message}");
}