using System.Collections.Generic;
using NexusTrainer.Models;

namespace NexusTrainer.Services;

public interface IDemoDataService
{
    List<GameProfile> GetDemoProfiles();
}

/// <summary>
/// Демо-данные: 5 игр × 4+ чита. Адреса — условные (для оффлайн-демонстрации).
/// </summary>
public sealed class DemoDataService : IDemoDataService
{
    public List<GameProfile> GetDemoProfiles() => new()
    {
        Witcher3(), GtaV(), DarkSouls3(), Fallout4(), Minecraft()
    };

    private static GameProfile Witcher3() => new()
    {
        Name = "The Witcher 3: Wild Hunt",
        ProcessName = "witcher3.exe",
        IconGlyph = "◈",
        Tags = "RPG, Фэнтези, Открытый мир",
        Notes = "Единоличный режим. Все адреса условны.",
        Cheats = new()
        {
            new() { Name = "Здоровье Геральта", Category = CheatCategory.Character, Type = CheatType.Float, Address = 0x14C5A1F0, DesiredValue = "10000" },
            new() { Name = "Выносливость", Category = CheatCategory.Character, Type = CheatType.Float, Address = 0x14C5A200, DesiredValue = "9999" },
            new() { Name = "Золотые кроны", Category = CheatCategory.Resources, Type = CheatType.Int32, Address = 0x14C5A310, DesiredValue = "999999" },
            new() { Name = "Очки навыков", Category = CheatCategory.Character, Type = CheatType.Int32, Address = 0x14C5A320, DesiredValue = "100" },
            new() { Name = "Скорость Плотвы", Category = CheatCategory.Speed, Type = CheatType.Float, Address = 0x14C5A340, DesiredValue = "2.5" }
        }
    };

    private static GameProfile GtaV() => new()
    {
        Name = "Grand Theft Auto V (Single)",
        ProcessName = "GTA5.exe",
        IconGlyph = "▣",
        Tags = "Action, Открытый мир",
        Cheats = new()
        {
            new() { Name = "Деньги Майкла", Category = CheatCategory.Resources, Type = CheatType.Int32, Address = 0x0F2A0010, DesiredValue = "999999999" },
            new() { Name = "Деньги Тревора", Category = CheatCategory.Resources, Type = CheatType.Int32, Address = 0x0F2A0014, DesiredValue = "999999999" },
            new() { Name = "Деньги Франклина", Category = CheatCategory.Resources, Type = CheatType.Int32, Address = 0x0F2A0018, DesiredValue = "999999999" },
            new() { Name = "Здоровье", Category = CheatCategory.Character, Type = CheatType.Float, Address = 0x0F2A0100, DesiredValue = "200" },
            new() { Name = "Броня", Category = CheatCategory.Character, Type = CheatType.Float, Address = 0x0F2A0108, DesiredValue = "200" },
            new() { Name = "Уровень розыска", Category = CheatCategory.World, Type = CheatType.Int32, Address = 0x0F2A02A0, DesiredValue = "0" }
        }
    };

    private static GameProfile DarkSouls3() => new()
    {
        Name = "Dark Souls III",
        ProcessName = "DarkSoulsIII.exe",
        IconGlyph = "☗",
        Tags = "Souls-like, Action-RPG",
        Cheats = new()
        {
            new() { Name = "HP", Category = CheatCategory.Character, Type = CheatType.Int32, Address = 0x2B0A0000, DesiredValue = "1999" },
            new() { Name = "Выносливость (FP)", Category = CheatCategory.Character, Type = CheatType.Int32, Address = 0x2B0A0004, DesiredValue = "500" },
            new() { Name = "Стамина", Category = CheatCategory.Character, Type = CheatType.Int32, Address = 0x2B0A0008, DesiredValue = "300" },
            new() { Name = "Очки душ", Category = CheatCategory.Resources, Type = CheatType.Int32, Address = 0x2B0A0100, DesiredValue = "99999999" },
            new() { Name = "Эстусы", Category = CheatCategory.Items, Type = CheatType.Int32, Address = 0x2B0A0200, DesiredValue = "15" }
        }
    };

    private static GameProfile Fallout4() => new()
    {
        Name = "Fallout 4",
        ProcessName = "Fallout4.exe",
        IconGlyph = "☢",
        Tags = "RPG, Постапокалипсис",
        Cheats = new()
        {
            new() { Name = "HP", Category = CheatCategory.Character, Type = CheatType.Float, Address = 0x3D0B0000, DesiredValue = "500" },
            new() { Name = "AP (Очки действий)", Category = CheatCategory.Character, Type = CheatType.Float, Address = 0x3D0B0008, DesiredValue = "300" },
            new() { Name = "Крышки", Category = CheatCategory.Resources, Type = CheatType.Int32, Address = 0x3D0B0100, DesiredValue = "999999" },
            new() { Name = "Вес", Category = CheatCategory.Character, Type = CheatType.Float, Address = 0x3D0B0010, DesiredValue = "9999" },
            new() { Name = "Уровень", Category = CheatCategory.Character, Type = CheatType.Int32, Address = 0x3D0B0200, DesiredValue = "100" }
        }
    };

    private static GameProfile Minecraft() => new()
    {
        Name = "Minecraft (Java)",
        ProcessName = "javaw.exe",
        IconGlyph = "◼",
        Tags = "Sandbox, Крафтинг",
        Cheats = new()
        {
            new() { Name = "Здоровье", Category = CheatCategory.Character, Type = CheatType.Float, Address = 0x48C00000, DesiredValue = "20" },
            new() { Name = "Голод", Category = CheatCategory.Character, Type = CheatType.Int32, Address = 0x48C00010, DesiredValue = "20" },
            new() { Name = "XP", Category = CheatCategory.Resources, Type = CheatType.Int32, Address = 0x48C00020, DesiredValue = "9999" },
            new() { Name = "Режим игры (0/1/3)", Category = CheatCategory.World, Type = CheatType.Int32, Address = 0x48C00030, DesiredValue = "1" }
        }
    };
}
