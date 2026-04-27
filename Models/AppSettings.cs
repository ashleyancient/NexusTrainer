using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusTrainer.Models;

public partial class AppSettings : ObservableObject
{
    // Интерфейс
    [ObservableProperty] private string _accentColor = "#7B2FFF";
    [ObservableProperty] private bool _animationsEnabled = true;
    [ObservableProperty] private bool _showScanline = true;
    [ObservableProperty] private double _uiScale = 1.0;

    // Безопасность / Stealth
    [ObservableProperty] private bool _stealthMode;
    [ObservableProperty] private bool _hideFromTaskbar;
    [ObservableProperty] private bool _randomizeProcessName;

    // Производительность
    [ObservableProperty] private int _scanIntervalSeconds = 2;
    [ObservableProperty] private int _memoryPollMs = 100;
    [ObservableProperty] private bool _autoConnectKnownGames = true;
}
