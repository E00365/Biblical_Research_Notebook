using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sasd.BiblicalResearchNotebook.Infrastructure.JsonStorage;

/// <summary>
/// Creates consistent JSON options for the local workspace file.
/// </summary>
public static class JsonOptionsFactory
{
    /// <summary>Creates JSON options with indented output and enum strings.</summary>
    public static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
