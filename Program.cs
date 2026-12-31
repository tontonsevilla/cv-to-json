using System.Text;
using CvToJson.Models;
using CvToJson.Services;

Console.OutputEncoding = Encoding.UTF8;

var profile = new CandidateProfile(
    "Alex Santos",
    new List<Fact>
    {
        new("EXP-001",
            FactKind.Experience,
            "Built and maintained 6 modules of a billing system in ASP.NET Core MVC",
            "Lakeview Billing Solutions, April 2024 to present",
            new List<string> { "C#", "ASP.NET Core MVC", "Razor" }),

        new("EDU-001",
            FactKind.Education,
            "Earned a Bachelor of Science in Information Technology in 2022",
            "Example State University",
            new List<string>())
    });

var outputPath = Path.GetFullPath("profile.json");
await ProfileJsonWriter.SaveAsync(profile, outputPath);

Console.WriteLine(ProfileJsonWriter.ToJson(profile));
Console.WriteLine($"Saved to: {outputPath}");