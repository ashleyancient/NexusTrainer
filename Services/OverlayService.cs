using System;
using System.Windows;
using NexusTrainer.Models;

namespace NexusTrainer.Services;

public interface IOverlayService
{
    OverlaySettings Settings { get; }
    bool IsShown { get; }
    void Show();
    void Hide();
    void Toggle();
    void Refresh();
}

/// <summary>
/// Управляет экземпляром OverlayWindow (создаётся по требованию).
/// </summary>
public sealed class OverlayService : IOverlayService
{
    private readonly ILogService _log;
    private Window? _window;

    public OverlaySettings Settings { get; } = new();
    public bool IsShown => _window is { IsVisible: true };

    public OverlayService(ILogService log) => _log = log;

    public void Show()
    {
        _window ??= new Views.OverlayWindow { DataContext = Settings };
        _window.Show();
        Settings.IsVisible = true;
        _log.Info("Overlay", "Оверлей включён");
    }

    public void Hide()
    {
        _window?.Hide();
        Settings.IsVisible = false;
        _log.Info("Overlay", "Оверлей скрыт");
    }

    public void Toggle()
    {
        if (IsShown) Hide(); else Show();
    }

    public void Refresh()
    {
        if (_window is null) return;
        // Применяем свойства настройки, перечитывая DataContext
        _window.Opacity = Settings.Opacity;
    }
}
