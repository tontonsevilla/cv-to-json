namespace CvToJson.Extraction;

public interface IFactExtractor
{
    Task<ExtractedCv> ExtractAsync(string cvText, CancellationToken cancellationToken = default);
}