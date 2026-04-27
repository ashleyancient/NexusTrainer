using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusTrainer.Models;
using NexusTrainer.Services;

namespace NexusTrainer.ViewModels;

public partial class ConnectionViewModel : ObservableObject
{
    private readonly IProcessScannerService _scanner;
    private readonly IMemoryService _memory;
    private readonly ILogService _log;
    private readonly INotificationService _toast;
    private readonly IProfileService _profile;

    public ObservableCollection<ProcessInfo> Processes => _scanner.Processes;
    public ObservableCollection<GameProfile> RecentGames => _profile.Profiles;

    public ICollectionView ProcessesView { get; }

    [ObservableProperty] private string _filter = string.Empty;
    [ObservableProperty] private ProcessInfo? _selected;
    [ObservableProperty] private bool _autoConnect;

    public ConnectionViewModel(IProcessScannerService scanner, IMemoryService memory,
        ILogService log, INotificationService toast, IProfileService profile)
    {
        _scanner = scanner; _memory = memory; _log = log; _toast = toast; _profile = profile;

        ProcessesView = CollectionViewSource.GetDefaultView(Processes);
        ProcessesView.Filter = o =>
        {
            if (o is not ProcessInfo p) return false;
            if (string.IsNullOrWhiteSpace(Filter)) return true;
            return p.Name.Contains(Filter, System.StringComparison.OrdinalIgnoreCase)
                   || p.Title.Contains(Filter, System.StringComparison.OrdinalIgnoreCase)
                   || p.Pid.ToString().Contains(Filter);
        };

        _scanner.Start();
    }

    partial void OnFilterChanged(string value) => ProcessesView.Refresh();

    [RelayCommand]
    private void Refresh()
    {
        _scanner.RefreshNow();
        _toast.Show("Список процессов обновлён", ToastType.Info);
    }

    [RelayCommand]
    private void Connect()
    {
        if (Selected is null)
        {
            _toast.Show("Выберите процесс в списке", ToastType.Warning);
            return;
        }

        if (_memory.Attach(Selected.Pid))
            _toast.Show($"Подключено: {Selected.Name}", ToastType.Success);
        else
            _toast.Show("Не удалось подключиться", ToastType.Error);
    }

    [RelayCommand]
    private void Disconnect()
    {
        _memory.Detach();
        _toast.Show("Отключено от игры", ToastType.Info);
    }

    [RelayCommand]
    private void ConnectToRecent(GameProfile? p)
    {
        if (p is null) return;
        foreach (var proc in Processes)
        {
            if (string.Equals(proc.Name + ".exe", p.ProcessName, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(proc.Name, p.ProcessName, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(proc.Name, System.IO.Path.GetFileNameWithoutExtension(p.ProcessName),
                    System.StringComparison.OrdinalIgnoreCase))
            {
                _memory.Attach(proc.Pid);
                _toast.Show($"Авто-подключение: {p.Name}", ToastType.Success);
                return;
            }
        }
        _toast.Show($"Процесс {p.ProcessName} не найден", ToastType.Warning);
    }
}
