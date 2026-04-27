using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows.Threading;
using NexusTrainer.Models;

namespace NexusTrainer.Services;

public interface IProcessScannerService
{
    ObservableCollection<ProcessInfo> Processes { get; }
    void Start();
    void Stop();
    void RefreshNow();
}

/// <summary>
/// Периодическое сканирование запущенных процессов (каждые 2 сек).
/// </summary>
public sealed class ProcessScannerService : IProcessScannerService
{
    private readonly ILogService _log;
    private readonly DispatcherTimer _timer;

    public ObservableCollection<ProcessInfo> Processes { get; } = new();

    public ProcessScannerService(ILogService log)
    {
        _log = log;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _timer.Tick += (_, _) => RefreshNow();
    }

    public void Start()
    {
        RefreshNow();
        _timer.Start();
        _log.Info("Scanner", "Запущено периодическое сканирование процессов");
    }

    public void Stop() => _timer.Stop();

    public void RefreshNow()
    {
        try
        {
            var list = new List<ProcessInfo>();
            foreach (var p in Process.GetProcesses())
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(p.ProcessName)) continue;
                    if (p.Id == Environment.ProcessId) continue;

                    list.Add(new ProcessInfo
                    {
                        Pid = p.Id,
                        Name = p.ProcessName,
                        Title = p.MainWindowTitle ?? string.Empty,
                        MemoryBytes = p.WorkingSet64
                    });
                }
                catch { /* процесс мог завершиться */ }
            }

            var ordered = list.OrderByDescending(x => x.MemoryBytes).ToList();
            Processes.Clear();
            foreach (var pi in ordered) Processes.Add(pi);
        }
        catch (Exception ex)
        {
            _log.Error("Scanner", ex.Message);
        }
    }
}
