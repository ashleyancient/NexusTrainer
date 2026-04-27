using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusTrainer.Models;

/// <summary>
/// Профиль одной игры: метаданные + набор читов + назначенные хоткеи.
/// </summary>
public partial class GameProfile : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _processName = string.Empty;
    [ObservableProperty] private string _iconGlyph = "◈";          // символьная иконка
    [ObservableProperty] private string _tags = string.Empty;     // "RPG, Fantasy"
    [ObservableProperty] private DateTime _createdAt = DateTime.Now;
    [ObservableProperty] private DateTime _modifiedAt = DateTime.Now;
    [ObservableProperty] private string _notes = string.Empty;

    public ObservableCollection<CheatItem> Cheats { get; set; } = new();
    public ObservableCollection<HotkeyBinding> Hotkeys { get; set; } = new();

    public string DateFormatted => ModifiedAt.ToString("dd.MM.yyyy HH:mm");
}
