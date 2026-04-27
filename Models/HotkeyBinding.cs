using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusTrainer.Models;

public enum HotkeyAction
{
    ApplyAllCheats,
    ResetAllCheats,
    ToggleOverlay,
    ToggleStealth,
    ToggleCheat,   // требует CheatId
    QuickSave,
    QuickLoad
}

/// <summary>
/// Привязка действия к глобальной горячей клавише.
/// </summary>
public partial class HotkeyBinding : ObservableObject
{
    public Guid Id { get; init; } = Guid.NewGuid();

    [ObservableProperty] private string _actionName = string.Empty;
    [ObservableProperty] private HotkeyAction _action;
    [ObservableProperty] private Key _key = Key.None;
    [ObservableProperty] private ModifierKeys _modifiers = ModifierKeys.None;
    [ObservableProperty] private bool _isGlobal = true;
    [ObservableProperty] private bool _isActive = true;
    [ObservableProperty] private Guid? _targetCheatId;

    public string DisplayName
    {
        get
        {
            if (Key == Key.None) return "— не назначена —";
            var mods = "";
            if (Modifiers.HasFlag(ModifierKeys.Control)) mods += "Ctrl + ";
            if (Modifiers.HasFlag(ModifierKeys.Alt)) mods += "Alt + ";
            if (Modifiers.HasFlag(ModifierKeys.Shift)) mods += "Shift + ";
            return mods + Key;
        }
    }

    public string StatusText => IsActive ? "Активна" : "Отключена";

    partial void OnKeyChanged(Key value) => OnPropertyChanged(nameof(DisplayName));
    partial void OnModifiersChanged(ModifierKeys value) => OnPropertyChanged(nameof(DisplayName));
    partial void OnIsActiveChanged(bool value) => OnPropertyChanged(nameof(StatusText));
}
