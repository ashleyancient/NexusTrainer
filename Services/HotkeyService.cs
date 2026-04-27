using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using NexusTrainer.Helpers;
using NexusTrainer.Models;

namespace NexusTrainer.Services;

public interface IHotkeyService
{
    bool Register(HotkeyBinding binding, Action handler);
    void Unregister(Guid bindingId);
    void UnregisterAll();
    void Bind(Window window);
}

/// <summary>
/// Глобальные горячие клавиши через RegisterHotKey + WM_HOTKEY.
/// Сервис принимает главный Window при загрузке, чтобы получить HwndSource.
/// </summary>
public sealed class HotkeyService : IHotkeyService
{
    private readonly ILogService _log;
    private readonly Dictionary<int, Action> _handlers = new();
    private readonly Dictionary<Guid, int> _idsByBinding = new();
    private int _nextId = 0x9000;
    private HwndSource? _source;
    private IntPtr _hwnd = IntPtr.Zero;

    public HotkeyService(ILogService log) => _log = log;

    public void Bind(Window window)
    {
        var helper = new WindowInteropHelper(window);
        helper.EnsureHandle();
        _hwnd = helper.Handle;
        _source = HwndSource.FromHwnd(_hwnd);
        _source?.AddHook(WndProc);
    }

    public bool Register(HotkeyBinding binding, Action handler)
    {
        if (_hwnd == IntPtr.Zero) return false;
        if (binding.Key == Key.None) return false;

        uint mod = 0;
        if (binding.Modifiers.HasFlag(ModifierKeys.Alt)) mod |= (uint)NativeMethods.HotkeyModifiers.Alt;
        if (binding.Modifiers.HasFlag(ModifierKeys.Control)) mod |= (uint)NativeMethods.HotkeyModifiers.Control;
        if (binding.Modifiers.HasFlag(ModifierKeys.Shift)) mod |= (uint)NativeMethods.HotkeyModifiers.Shift;
        if (binding.Modifiers.HasFlag(ModifierKeys.Windows)) mod |= (uint)NativeMethods.HotkeyModifiers.Win;

        uint vk = (uint)KeyInterop.VirtualKeyFromKey(binding.Key);
        int id = _nextId++;

        if (NativeMethods.RegisterHotKey(_hwnd, id, mod, vk))
        {
            _handlers[id] = handler;
            _idsByBinding[binding.Id] = id;
            _log.Success("Hotkey", $"Зарегистрирована: {binding.DisplayName} → {binding.ActionName}");
            return true;
        }

        _log.Warn("Hotkey", $"Не удалось зарегистрировать {binding.DisplayName} (возможен конфликт)");
        return false;
    }

    public void Unregister(Guid bindingId)
    {
        if (!_idsByBinding.TryGetValue(bindingId, out int id)) return;
        NativeMethods.UnregisterHotKey(_hwnd, id);
        _handlers.Remove(id);
        _idsByBinding.Remove(bindingId);
    }

    public void UnregisterAll()
    {
        foreach (var id in _handlers.Keys) NativeMethods.UnregisterHotKey(_hwnd, id);
        _handlers.Clear();
        _idsByBinding.Clear();
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == NativeMethods.WM_HOTKEY)
        {
            int id = wParam.ToInt32();
            if (_handlers.TryGetValue(id, out var h))
            {
                try { h(); } catch (Exception ex) { _log.Error("Hotkey", ex.Message); }
                handled = true;
            }
        }
        return IntPtr.Zero;
    }
}
