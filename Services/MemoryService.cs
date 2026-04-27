using System;
using System.Diagnostics;
using System.Text;
using NexusTrainer.Helpers;
using NexusTrainer.Models;

namespace NexusTrainer.Services;

public interface IMemoryService
{
    bool IsAttached { get; }
    Process? AttachedProcess { get; }
    event EventHandler? AttachedChanged;

    bool Attach(int pid);
    void Detach();

    bool TryRead(long address, CheatType type, out string value);
    bool TryWrite(long address, CheatType type, string value);
}

/// <summary>
/// Работа с памятью подключённой игры через kernel32 P/Invoke.
/// VirtualProtectEx используется для временного снятия защиты перед записью.
/// </summary>
public sealed class MemoryService : IMemoryService, IDisposable
{
    private readonly ILogService _log;
    private IntPtr _handle = IntPtr.Zero;
    private Process? _process;

    public bool IsAttached => _handle != IntPtr.Zero && _process is { HasExited: false };
    public Process? AttachedProcess => _process;
    public event EventHandler? AttachedChanged;

    public MemoryService(ILogService log) => _log = log;

    public bool Attach(int pid)
    {
        Detach();
        try
        {
            _process = Process.GetProcessById(pid);
            var access = NativeMethods.ProcessAccessFlags.VMOperation
                         | NativeMethods.ProcessAccessFlags.VMRead
                         | NativeMethods.ProcessAccessFlags.VMWrite
                         | NativeMethods.ProcessAccessFlags.QueryInformation;
            _handle = NativeMethods.OpenProcess(access, false, pid);

            if (_handle == IntPtr.Zero)
            {
                _log.Error("Memory", $"OpenProcess не удался для PID {pid}");
                _process = null;
                return false;
            }

            _log.Success("Memory", $"Подключено к {_process.ProcessName} (PID {pid})");
            AttachedChanged?.Invoke(this, EventArgs.Empty);
            return true;
        }
        catch (Exception ex)
        {
            _log.Error("Memory", $"Ошибка подключения: {ex.Message}");
            return false;
        }
    }

    public void Detach()
    {
        if (_handle != IntPtr.Zero)
        {
            NativeMethods.CloseHandle(_handle);
            _handle = IntPtr.Zero;
        }
        _process = null;
        AttachedChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool TryRead(long address, CheatType type, out string value)
    {
        value = "—";
        if (!IsAttached) return false;

        int size = SizeOf(type);
        var buf = new byte[size == 0 ? 256 : size];
        if (!NativeMethods.ReadProcessMemory(_handle, (IntPtr)address, buf, buf.Length, out int read))
            return false;

        value = Decode(buf, type, read);
        return true;
    }

    public bool TryWrite(long address, CheatType type, string value)
    {
        if (!IsAttached) return false;
        byte[]? buf = Encode(value, type);
        if (buf is null) return false;

        // Снимаем защиту, чтобы запись прошла даже в read-only регионах.
        NativeMethods.VirtualProtectEx(_handle, (IntPtr)address, (UIntPtr)buf.Length,
            (uint)NativeMethods.MemoryProtection.PageExecuteReadWrite, out uint old);

        bool ok = NativeMethods.WriteProcessMemory(_handle, (IntPtr)address, buf, buf.Length, out _);

        // Восстанавливаем исходные права
        NativeMethods.VirtualProtectEx(_handle, (IntPtr)address, (UIntPtr)buf.Length, old, out _);

        if (ok) _log.Success("Memory", $"Запись 0x{address:X8} = {value}");
        else _log.Error("Memory", $"WriteProcessMemory не удался по адресу 0x{address:X8}");
        return ok;
    }

    private static int SizeOf(CheatType t) => t switch
    {
        CheatType.Byte => 1,
        CheatType.Bool => 1,
        CheatType.Int32 => 4,
        CheatType.Float => 4,
        CheatType.Int64 => 8,
        CheatType.Double => 8,
        CheatType.String => 0,
        _ => 4
    };

    private static string Decode(byte[] buf, CheatType type, int read) => type switch
    {
        CheatType.Byte => buf[0].ToString(),
        CheatType.Bool => (buf[0] != 0).ToString(),
        CheatType.Int32 => BitConverter.ToInt32(buf, 0).ToString(),
        CheatType.Int64 => BitConverter.ToInt64(buf, 0).ToString(),
        CheatType.Float => BitConverter.ToSingle(buf, 0).ToString("F3"),
        CheatType.Double => BitConverter.ToDouble(buf, 0).ToString("F3"),
        CheatType.String => Encoding.UTF8.GetString(buf, 0, read).TrimEnd('\0'),
        _ => "?"
    };

    private static byte[]? Encode(string value, CheatType type)
    {
        try
        {
            return type switch
            {
                CheatType.Byte => new[] { byte.Parse(value) },
                CheatType.Bool => new byte[] { bool.Parse(value) ? (byte)1 : (byte)0 },
                CheatType.Int32 => BitConverter.GetBytes(int.Parse(value)),
                CheatType.Int64 => BitConverter.GetBytes(long.Parse(value)),
                CheatType.Float => BitConverter.GetBytes(float.Parse(value,
                    System.Globalization.CultureInfo.InvariantCulture)),
                CheatType.Double => BitConverter.GetBytes(double.Parse(value,
                    System.Globalization.CultureInfo.InvariantCulture)),
                CheatType.String => Encoding.UTF8.GetBytes(value + "\0"),
                _ => null
            };
        }
        catch
        {
            return null;
        }
    }

    public void Dispose() => Detach();
}
