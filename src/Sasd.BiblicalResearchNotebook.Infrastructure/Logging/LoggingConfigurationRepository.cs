using System.Text.Json;
using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;
using Sasd.BiblicalResearchNotebook.Infrastructure.JsonStorage;

namespace Sasd.BiblicalResearchNotebook.Infrastructure.Logging;

/// <summary>
/// Loads and creates the local logging configuration file.
/// </summary>
public sealed class LoggingConfigurationRepository
{
    private readonly AppDataPathProvider _pathProvider;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>Creates a configuration repository using AppData paths.</summary>
    public LoggingConfigurationRepository(AppDataPathProvider pathProvider)
    {
        _pathProvider = pathProvider;
        _jsonOptions = JsonOptionsFactory.Create();
    }

    /// <summary>
    /// Loads logging options. If no configuration file exists, a default file is created.
    /// </summary>
    /// <returns>The loaded or default logging options.</returns>
    public LoggingOptions LoadOrCreate()
    {
        var configurationFilePath = _pathProvider.GetLoggingConfigurationFilePath();
        var directory = Path.GetDirectoryName(configurationFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(configurationFilePath))
        {
            var defaultOptions = new LoggingOptions();
            Save(configurationFilePath, defaultOptions);
            return defaultOptions;
        }

        try
        {
            var json = File.ReadAllText(configurationFilePath);
            return JsonSerializer.Deserialize<LoggingOptions>(json, _jsonOptions) ?? new LoggingOptions();
        }
        catch (JsonException)
        {
            return new LoggingOptions();
        }
        catch (IOException)
        {
            return new LoggingOptions();
        }
        catch (UnauthorizedAccessException)
        {
            return new LoggingOptions();
        }
    }

    private void Save(string configurationFilePath, LoggingOptions options)
    {
        var json = JsonSerializer.Serialize(options, _jsonOptions);
        File.WriteAllText(configurationFilePath, json);
    }
}
