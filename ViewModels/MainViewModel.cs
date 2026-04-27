using System;
using System.Diagnostics;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusTrainer.Services;

namespace NexusTrainer.ViewModels;

/// <summary>
/// Корневая VM, управляющая навигацией между 7 вкладками и глобальным состоянием.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly ILogService _log;
    private readonly INotificationService _toast;
    private readonly IMemoryService _memory;
    private readonly IOverlayService _overlay;
    private readonly IProfileService _profile;
    private readonly IDemoDataService _demo;

    public ConnectionViewModel ConnectionVm { get; }
    public CheatsViewModel CheatsVm { get; }
    public OverlaySettingsViewModel OverlayVm { get; }
    public HotkeysViewModel HotkeysVm { get; }
    public ProfilesViewModel ProfilesVm { get; }
    public LogViewModel LogVm { get; }
    public SettingsViewModel SettingsVm { get; }

    [ObservableProperty] private string _currentTab = "connection";
    [ObservableProperty] private string _currentTabTitle = "ПОДКЛЮЧЕНИЕ";
    [ObservableProperty] private string _connectionStatus = "Ожидание...";
    [ObservableProperty] private bool _isConnected;
    [ObservableProperty] private bool _stealthMode;

    // Статус-бар
    [ObservableProperty] private string _cpuUsage = "CPU: 0%";
    [ObservableProperty] private string _ramUsage = "RAM: 0 МБ";
    [ObservableProperty] private string _protectionStatus = "Защита: STEALTH OFF";
    [ObservableProperty] private string _uptime = "00:00:00";

    private readonly DateTime _startedAt = DateTime.Now;

    public MainViewModel(
        ILogService log, INotificationService toast,
        IMemoryService memory, IOverlayService overlay,
        IProfileService profile, IDemoDataService demo,
        ConnectionViewModel conn, CheatsViewModel cheats, OverlaySettingsViewModel ov,
        HotkeysViewModel hk, ProfilesViewModel pv, LogViewModel lv, SettingsViewModel sv)
    {
        _log = log; _toast = toast; _memory = memory; _overlay = overlay;
        _profile = profile; _demo = demo;

        ConnectionVm = conn; CheatsVm = cheats; OverlayVm = ov;
        HotkeysVm = hk; ProfilesVm = pv; LogVm = lv; SettingsVm = sv;

        _memory.AttachedChanged += (_, _) =>
        {
            IsConnected = _memory.IsAttached;
            ConnectionStatus = IsConnected
                ? $"Подключено: {_memory.AttachedProcess?.ProcessName} (PID {_memory.AttachedProcess?.Id})"
                : "Не подключено";
        };

        // Первоначально наполняем профили демо-данными, если их нет
        _profile.LoadAll();
        if (_profile.Profiles.Count == 0)
        {
            foreach (var p in _demo.GetDemoProfiles())
                _profile.Save(p);
        }
        _profile.LoadAll();

        log.Info("System", "NEXUS TRAINER загружен");

        // Таймер для статус-бара
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) => UpdateStatusBar();
        timer.Start();
    }

    private void UpdateStatusBar()
    {
        var ts = DateTime.Now - _startedAt;
        Uptime = ts.ToString(@"hh\:mm\:ss");

        try
        {
            var proc = Process.GetCurrentProcess();
            RamUsage = $"RAM: {proc.WorkingSet64 / 1024 / 1024} МБ";
            CpuUsage = $"CPU: {proc.TotalProcessorTime.TotalSeconds:F1}s";
        }
        catch { /* ignore */ }
    }

    partial void OnStealthModeChanged(bool value)
    {
        ProtectionStatus = value ? "Защита: STEALTH ON" : "Защита: STEALTH OFF";
        _toast.Show(value ? "Stealth-режим включён" : "Stealth-режим выключен",
            value ? ToastType.Success : ToastType.Info);
        _log.Info("Stealth", ProtectionStatus);
    }

    [RelayCommand]
    private void Navigate(string? tab)
    {
        if (string.IsNullOrEmpty(tab)) return;
        CurrentTab = tab;
        CurrentTabTitle = tab switch
        {
            "connection" => "ПОДКЛЮЧЕНИЕ",
            "cheats" => "ЧИТЫ",
            "overlay" => "ОВЕРЛЕЙ",
            "hotkeys" => "ХОТКЕИ",
            "profiles" => "ПРОФИЛИ",
            "log" => "ЖУРНАЛ",
            "settings" => "НАСТРОЙКИ",
            _ => "NEXUS"
        };
    }
}
