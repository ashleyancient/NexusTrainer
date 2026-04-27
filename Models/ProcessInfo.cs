using System.Windows.Media;

namespace NexusTrainer.Models;

/// <summary>
/// Информация о процессе для списка подключения.
/// </summary>
public sealed class ProcessInfo
{
    public int Pid { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public long MemoryBytes { get; init; }
    public string? IconPath { get; init; }
    public ImageSource? Icon { get; init; }

    public string MemoryFormatted => MemoryBytes switch
    {
        >= 1024L * 1024 * 1024 => $"{MemoryBytes / 1024d / 1024 / 1024:F2} ГБ",
        >= 1024 * 1024 => $"{MemoryBytes / 1024d / 1024:F1} МБ",
        >= 1024 => $"{MemoryBytes / 1024d:F0} КБ",
        _ => $"{MemoryBytes} Б"
    };
}
