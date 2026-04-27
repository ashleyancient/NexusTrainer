using System;

namespace NexusTrainer.Models;

public enum LogLevel
{
    Info,
    Success,
    Warning,
    Error,
    Debug
}

/// <summary>
/// Строка журнала действий.
/// </summary>
public sealed class LogEntry
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public LogLevel Level { get; init; } = LogLevel.Info;
    public string Category { get; init; } = "System";
    public string Message { get; init; } = string.Empty;

    public string TimeFormatted => Timestamp.ToString("HH:mm:ss.fff");
    public string LevelText => Level.ToString().ToUpperInvariant();
}
