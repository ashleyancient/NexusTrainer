using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusTrainer.Models;
using NexusTrainer.Services;

namespace NexusTrainer.ViewModels;

public partial class HotkeysViewModel : ObservableObject
{
    private readonly IHotkeyService _hotkey;
    private readonly INotificationService _toast;
    private readonly ILogService _log;

    public ObservableCollection<HotkeyBinding> Bindings { get; } = new();

    [ObservableProperty] private HotkeyBinding? _selected;
    [ObservableProperty] private bool _isRecording;

    public HotkeysViewModel(IHotkeyService hotkey, INotificationService toast, ILogService log)
    {
        _hotkey = hotkey; _toast = toast; _log = log;

        // Стандартные действия
        Bindings.Add(new HotkeyBinding { ActionName = "Применить все читы", Action = HotkeyAction.ApplyAllCheats });
        Bindings.Add(new HotkeyBinding { ActionName = "Сбросить все читы", Action = HotkeyAction.ResetAllCheats });
        Bindings.Add(new HotkeyBinding { ActionName = "Вкл/выкл оверлей", Action = HotkeyAction.ToggleOverlay });
        Bindings.Add(new HotkeyBinding { ActionName = "Stealth режим", Action = HotkeyAction.ToggleStealth });
        Bindings.Add(new HotkeyBinding { ActionName = "Быстрое сохранение", Action = HotkeyAction.QuickSave });
        Bindings.Add(new HotkeyBinding { ActionName = "Быстрая загрузка", Action = HotkeyAction.QuickLoad });
    }

    [RelayCommand]
    private void StartRecording(HotkeyBinding? b)
    {
        Selected = b;
        IsRecording = true;
        _toast.Show("Нажмите нужную комбинацию клавиш...", ToastType.Info);
    }

    [RelayCommand]
    private void StopRecording() => IsRecording = false;

    public bool HasConflict(HotkeyBinding b)
        => Bindings.Any(x => x.Id != b.Id && x.Key == b.Key && x.Modifiers == b.Modifiers && x.Key != System.Windows.Input.Key.None);

    [RelayCommand]
    private void Toggle(HotkeyBinding? b)
    {
        if (b is null) return;
        b.IsActive = !b.IsActive;
        _log.Info("Hotkey", $"{b.ActionName} → {b.StatusText}");
    }

    [RelayCommand]
    private void Clear(HotkeyBinding? b)
    {
        if (b is null) return;
        b.Key = System.Windows.Input.Key.None;
        b.Modifiers = System.Windows.Input.ModifierKeys.None;
    }
}
