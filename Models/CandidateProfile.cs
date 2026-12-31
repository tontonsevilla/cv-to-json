namespace CvToJson.Models;

public record CandidateProfile(
    string FullName,
    IReadOnlyList<Fact> Facts);