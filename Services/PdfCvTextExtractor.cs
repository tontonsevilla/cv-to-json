using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace CvToJson.Services;

public class PdfCvTextExtractor : ICvTextExtractor
{
    public string Extract(string path)
    {
        var result = new StringBuilder();

        using var pdf = PdfDocument.Open(path);
        foreach (var page in pdf.GetPages())
        {
            result.AppendLine(ContentOrderTextExtractor.GetText(page));
            result.AppendLine();
        }

        return result.ToString();
    }
}