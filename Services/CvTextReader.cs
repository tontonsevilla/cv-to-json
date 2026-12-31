namespace CvToJson.Services;

public static class CvTextReader
{
    private const int MinimumCharacters = 100;

    public static string Read(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"CV not found: {path}");

        ICvTextExtractor extractor = Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".pdf" => new PdfCvTextExtractor(),
            ".docx" => new DocxCvTextExtractor(),
            var other => throw new NotSupportedException(
                $"'{other}' files are not supported. Use a PDF or DOCX.")
        };

        var text = CvTextCleaner.Clean(extractor.Extract(path));

        if (text.Length < MinimumCharacters)
            throw new InvalidOperationException(
                "Almost no text was found. The CV is probably a scan or an image and needs OCR.");

        return text;
    }
}