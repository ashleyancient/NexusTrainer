using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using NexusTrainer.Models;

namespace NexusTrainer.Services;

public interface ILogService
{
    ObservableCollection<LogEntry> Entries { get; }
    void Info(string category, string message);
    void Success(string category, string message);
    void Warn(string category, string message);
    void Error(string category, string message);
    void Clear();
    void Export(string path);
}

public sealed class LogService : ILogService
{
    public ObservableCollection<LogEntry> Entries { get; } = new();

    private void Add(LogEntry e)
    {
        // Запись всегда должна быть в UI-потоке: коллекция привязывается к ListView.
        if (Application.Current?.Dispatcher is { } d && !d.CheckAccess())
            d.BeginInvoke(new Action(() => Entries.Insert(0, e)));
        else
            Entries.Insert(0, e);

        // Ограничим журнал 1000 последними записями, чтобы не переполнять память.
        while (Entries.Count > 1000) Entries.RemoveAt(Entries.Count - 1);
    }

    public void Info(string category, string message)
        => Add(new LogEntry { Level = LogLevel.Info, Category = category, Message = message });

    public void Success(string category, string message)
        => Add(new LogEntry { Level = LogLevel.Success, Category = category, Message = message });

    public void Warn(string category, string message)
        => Add(new LogEntry { Level = LogLevel.Warning, Category = category, Message = message });

    public void Error(string category, string message)
        => Add(new LogEntry { Level = LogLevel.Error, Category = category, Message = message });

    public void Clear() => Entries.Clear();

    public void Export(string path)
    {
        using var sw = new StreamWriter(path, false, System.Text.Encoding.UTF8);
        foreach (var e in Entries)
            sw.WriteLine($"[{e.TimeFormatted}] [{e.LevelText}] [{e.Category}] {e.Message}");
    }
}
