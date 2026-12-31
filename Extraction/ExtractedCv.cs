using System.ComponentModel;
using CvToJson.Models;

namespace CvToJson.Extraction;

public class ExtractedCv
{
    [Description("The candidate's full name")]
    public required string FullName { get; init; }

    [Description("Every job in the CV")]
    public required List<ExtractedJob> Jobs { get; init; }

    [Description("Every fact in the CV, one achievement or responsibility each")]
    public required List<ExtractedFact> Facts { get; init; }
}

public class ExtractedJob
{
    public required string Company { get; init; }
    public required string Title { get; init; }

    [Description("Start month as yyyy-MM, for example 2022-06. Null if not stated.")]
    public required string? StartDate { get; init; }

    [Description("End month as yyyy-MM. Null if this is the current job or not stated.")]
    public required string? EndDate { get; init; }

    public required bool IsCurrent { get; init; }

    [Description("False only if the CV says part-time, freelance or internship")]
    public required bool IsFullTime { get; init; }

    [Description("True if the job is software development")]
    public required bool IsDeveloperRole { get; init; }
}

public class ExtractedFact
{
    public required FactKind Kind { get; init; }

    [Description("The exact text copied from the CV that supports this fact")]
    public required string Evidence { get; init; }

    [Description("One sentence starting with a verb, without 'I'")]
    public required string Text { get; init; }

    [Description("Where the fact comes from, such as company and dates")]
    public required string Source { get; init; }

    [Description("Skills shown by this fact. Empty if none.")]
    public required List<string> Skills { get; init; }
}