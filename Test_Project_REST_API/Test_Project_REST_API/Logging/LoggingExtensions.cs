using Microsoft.Extensions.Logging;

namespace Infrastructure.Logging;

/// <summary>
/// Adds JSON file logging + simple console logging. Ship file to Kibana via Filebeat/Elastic Agent.
/// </summary>
public static class LoggingExtensions
{
    public static ILoggingBuilder AddJsonFileLogging(this ILoggingBuilder builder, IConfiguration cfg)
    {
        var path = cfg["Logging:File:Path"] ?? "logs/crx-log.json";
        var minLevel = cfg["Logging:File:MinLevel"] ?? "Information";

        builder.ClearProviders();
        builder.AddSimpleConsole(o =>
        {
            o.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ ";
            o.SingleLine = true;
        });

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        builder.AddProvider(new JsonFileLoggerProvider(path, minLevel));
        return builder;
    }
}

internal class JsonFileLoggerProvider : ILoggerProvider
{
    private readonly StreamWriter _writer;
    private readonly LogLevel _minLevel;

    public JsonFileLoggerProvider(string path, string minLevel)
    {
        _writer = new StreamWriter(File.Open(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite)) { AutoFlush = true };
        _minLevel = Enum.TryParse<LogLevel>(minLevel, true, out var lvl) ? lvl : LogLevel.Information;
    }

    public ILogger CreateLogger(string categoryName) => new JsonFileLogger(_writer, _minLevel, categoryName);
    public void Dispose() => _writer.Dispose();
}

internal class JsonFileLogger : ILogger
{
    private readonly StreamWriter _writer;
    private readonly LogLevel _minLevel;
    private readonly string _category;

    public JsonFileLogger(StreamWriter writer, LogLevel minLevel, string category)
    { _writer = writer; _minLevel = minLevel; _category = category; }

    public IDisposable BeginScope<TState>(TState state) => default!;
    public bool IsEnabled(LogLevel logLevel) => logLevel >= _minLevel;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;
        var obj = new
        {
            timestamp = DateTime.UtcNow.ToString("O"),
            level = logLevel.ToString(),
            category = _category,
            message = formatter(state, exception),
            exception = exception?.ToString()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(obj);
        _writer.WriteLine(json);
    }
}
