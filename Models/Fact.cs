namespace CvToJson.Models;

public record Fact(
    string Id,
    FactKind Kind,
    string Text,
    string Source,
    IReadOnlyList<string> Skills);