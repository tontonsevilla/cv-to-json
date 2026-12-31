using System.Text;
using System.Text.RegularExpressions;

namespace CvToJson.Services;

public static class CvTextCleaner
{
    public static string Clean(string text)
    {
        // Turns joined characters such as "ﬁ" back into "fi".
        text = text.Normalize(NormalizationForm.FormKC);

        text = text.Replace("\r\n", "\n").Replace('\r', '\n');
        text = Regex.Replace(text, @"[^\S\n]+", " ");   // repeated spaces and tabs
        text = Regex.Replace(text, @" ?\n ?", "\n");    // spaces around line breaks
        text = Regex.Replace(text, @"\n{3,}", "\n\n");  // extra blank lines

        return text.Trim();
    }
}