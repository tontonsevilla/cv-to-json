using System.Text;
using CvToJson.Services;

Console.OutputEncoding = Encoding.UTF8;

try
{
    var cvText = CvTextReader.Read("../../../CVs/Winston_Sevilla_CV_2026.docx");

    var outputPath = Path.GetFullPath("cv-text.txt");
    await File.WriteAllTextAsync(outputPath, cvText);

    Console.WriteLine(cvText);
    Console.WriteLine();
    Console.WriteLine($"{cvText.Length} characters saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.WriteLine($"Could not read the CV: {ex.Message}");
}