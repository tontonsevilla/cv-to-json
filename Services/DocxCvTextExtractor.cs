using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace CvToJson.Services;

public class DocxCvTextExtractor : ICvTextExtractor
{
    public string Extract(string path)
    {
        // ReadWrite sharing lets this work while the CV is open in Word.
        using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var word = WordprocessingDocument.Open(stream, false);

        var main = word.MainDocumentPart;
        var result = new StringBuilder();

        // Some CVs keep the name and contact details in the page header.
        if (main is not null)
        {
            foreach (var headerPart in main.HeaderParts)
                AppendParagraphs(headerPart.Header, result);
        }

        AppendParagraphs(main?.Document?.Body, result);
        return result.ToString();
    }

    private static void AppendParagraphs(OpenXmlElement? root, StringBuilder result)
    {
        if (root is null) return;

        // Descendants also finds paragraphs inside tables and text boxes.
        foreach (var paragraph in root.Descendants<Paragraph>())
        {
            // Word stores a second copy of each text box for old versions.
            if (paragraph.Ancestors<AlternateContentFallback>().Any()) continue;

            foreach (var element in paragraph.Descendants())
            {
                // Text box content is handled as its own paragraph.
                if (element.Ancestors<Paragraph>().FirstOrDefault() != paragraph) continue;

                if (element is Text text) result.Append(text.Text);
                else if (element is TabChar) result.Append('\t');
                else if (element is Break) result.AppendLine();
            }

            result.AppendLine();
        }
    }
}