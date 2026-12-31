using Microsoft.Extensions.AI;
using OllamaSharp;
using OllamaSharp.Models;

namespace CvToJson.Extraction;

public static class ChatClientFactory
{
    public static IChatClient Create(LlmSettings settings) =>
        settings.Provider.ToLowerInvariant() switch
        {
            "ollama" => CreateOllama(settings),
            _ => throw new NotSupportedException(
                $"LLM provider '{settings.Provider}' is not supported.")
        };

    private static IChatClient CreateOllama(LlmSettings settings)
    {
        // Local models can take longer than HttpClient's default 100 seconds.
        var http = new HttpClient
        {
            BaseAddress = new Uri(settings.Endpoint),
            Timeout = TimeSpan.FromMinutes(settings.TimeoutMinutes)
        };

        IChatClient ollama = new OllamaApiClient(http, settings.Model);

        return ollama.AsBuilder()
            .ConfigureOptions(options =>
                options.AddOllamaOption(OllamaOption.NumCtx, settings.ContextSize))
            .Build();
    }
}