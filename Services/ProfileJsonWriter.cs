using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using CvToJson.Models;

namespace CvToJson.Services;

public static class ProfileJsonWriter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string ToJson(CandidateProfile profile) =>
        JsonSerializer.Serialize(profile, Options);

    public static Task SaveAsync(CandidateProfile profile, string path) =>
        File.WriteAllTextAsync(path, ToJson(profile));
}