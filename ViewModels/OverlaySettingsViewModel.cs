using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusTrainer.Models;
using NexusTrainer.Services;

namespace NexusTrainer.ViewModels;

public partial class OverlaySettingsViewModel : ObservableObject
{
    private readonly IOverlayService _overlay;
    private readonly INotificationService _toast;

    public OverlaySettings Settings => _overlay.Settings;

    public OverlaySettingsViewModel(IOverlayService overlay, INotificationService toast)
    {
        _overlay = overlay; _toast = toast;
    }

    [RelayCommand]
    private void ToggleOverlay()
    {
        _overlay.Toggle();
        _toast.Show(_overlay.IsShown ? "Оверлей включён" : "Оверлей выключен",
            _overlay.IsShown ? ToastType.Success : ToastType.Info);
    }

    [RelayCommand]
    private void ApplyChanges()
    {
        _overlay.Refresh();
        _toast.Show("Параметры оверлея применены", ToastType.Success);
    }
}
