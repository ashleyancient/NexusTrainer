using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusTrainer.Models;

public enum CheatType
{
    Int32,
    Int64,
    Float,
    Double,
    Byte,
    Bool,
    String
}

public enum CheatCategory
{
    Character,   // Персонаж
    Resources,   // Ресурсы
    Speed,       // Скорость
    Items,       // Предметы
    World        // Мир
}

/// <summary>
/// Отдельный чит (параметр, который можно изменить / заморозить в памяти игры).
/// </summary>
public partial class CheatItem : ObservableObject
{
    public Guid Id { get; init; } = Guid.NewGuid();

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private CheatCategory _category;
    [ObservableProperty] private CheatType _type = CheatType.Int32;
    [ObservableProperty] private long _address;
    [ObservableProperty] private string _currentValue = "—";
    [ObservableProperty] private string _desiredValue = string.Empty;
    [ObservableProperty] private bool _isEnabled;
    [ObservableProperty] private bool _isFrozen;
    [ObservableProperty] private bool _isFavorite;

    public string AddressHex => $"0x{Address:X8}";
    public string AddressDec => Address.ToString();
}
