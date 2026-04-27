using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusTrainer.Models;
using NexusTrainer.Services;

namespace NexusTrainer.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly INotificationService _toast;

    public AppSettings Settings { get; } = new();
    public string Version => "NEXUS TRAINER v1.0.0";
    public string Build => $"Build {System.DateTime.Now:yyyyMMdd}";

    public SettingsViewModel(INotificationService toast) => _toast = toast;

    [RelayCommand]
    private void SaveSettings() => _toast.Show("Настройки сохранены", ToastType.Success);

    [RelayCommand]
    private void ResetDefaults()
    {
        Settings.AccentColor = "#7B2FFF";
        Settings.AnimationsEnabled = true;
        Settings.ShowScanline = true;
        Settings.UiScale = 1.0;
        Settings.StealthMode = false;
        Settings.ScanIntervalSeconds = 2;
        Settings.MemoryPollMs = 100;
        _toast.Show("Значения сброшены к умолчаниям", ToastType.Info);
    }
}
