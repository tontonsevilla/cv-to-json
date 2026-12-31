using Microsoft.Extensions.AI;

namespace CvToJson.Extraction;

public class LlmFactExtractor(IChatClient chatClient) : IFactExtractor
{
    private const int MaxAttempts = 2;

    public async Task<ExtractedCv> ExtractAsync(
        string cvText, CancellationToken cancellationToken = default)
    {
        List<ChatMessage> messages =
        [
            new(ChatRole.System, ExtractionPrompt.System),
            new(ChatRole.User, ExtractionPrompt.User(cvText))
        ];

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            var response = await chatClient.GetResponseAsync<ExtractedCv>(
                messages,
                new ChatOptions { Temperature = 0 },
                cancellationToken: cancellationToken);

            if (response.TryGetResult(out var result) && result.Facts.Count > 0)
                return result;
        }

        throw new InvalidOperationException(
            "The model did not return usable facts. Try a larger model or context size.");
    }
}