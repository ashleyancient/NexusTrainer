using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusTrainer.Models;
using NexusTrainer.Services;

namespace NexusTrainer.ViewModels;

public partial class CheatsViewModel : ObservableObject
{
    private readonly IMemoryService _memory;
    private readonly ILogService _log;
    private readonly INotificationService _toast;
    private readonly IProfileService _profile;

    public ObservableCollection<CheatItem> Cheats { get; } = new();
    public ICollectionView CheatsView { get; }

    [ObservableProperty] private CheatCategory _activeCategory = CheatCategory.Character;
    [ObservableProperty] private GameProfile? _activeProfile;

    public CheatsViewModel(IMemoryService memory, ILogService log,
        INotificationService toast, IProfileService profile)
    {
        _memory = memory; _log = log; _toast = toast; _profile = profile;

        CheatsView = CollectionViewSource.GetDefaultView(Cheats);
        CheatsView.Filter = o => o is CheatItem c && c.Category == ActiveCategory;

        // Попытаемся взять первый демо-профиль
        if (_profile.Profiles.Count > 0)
            SetActiveProfile(_profile.Profiles.First());
    }

    partial void OnActiveCategoryChanged(CheatCategory value) => CheatsView.Refresh();

    public void SetActiveProfile(GameProfile profile)
    {
        ActiveProfile = profile;
        Cheats.Clear();
        foreach (var c in profile.Cheats) Cheats.Add(c);
        CheatsView.Refresh();
    }

    [RelayCommand]
    private void Apply(CheatItem? cheat)
    {
        if (cheat is null) return;
        if (!_memory.IsAttached)
        {
            _toast.Show("Сначала подключитесь к игре", ToastType.Warning);
            return;
        }

        if (_memory.TryWrite(cheat.Address, cheat.Type, cheat.DesiredValue))
        {
            cheat.CurrentValue = cheat.DesiredValue;
            _toast.Show($"Применено: {cheat.Name}", ToastType.Success);
        }
        else _toast.Show($"Ошибка записи: {cheat.Name}", ToastType.Error);
    }

    [RelayCommand]
    private void Freeze(CheatItem? cheat)
    {
        if (cheat is null) return;
        cheat.IsFrozen = !cheat.IsFrozen;
        _log.Info("Cheat", $"{(cheat.IsFrozen ? "Заморожен" : "Разморожен")}: {cheat.Name}");
    }

    [RelayCommand]
    private void ApplyAll()
    {
        if (!_memory.IsAttached)
        {
            _toast.Show("Нет подключения к игре", ToastType.Warning);
            return;
        }

        int ok = 0;
        foreach (var c in Cheats.Where(x => x.IsEnabled))
            if (_memory.TryWrite(c.Address, c.Type, c.DesiredValue)) ok++;

        _toast.Show($"Применено: {ok} читов", ToastType.Success);
    }

    [RelayCommand]
    private void ResetAll()
    {
        foreach (var c in Cheats) { c.IsEnabled = false; c.IsFrozen = false; }
        _toast.Show("Все читы сброшены", ToastType.Info);
    }
}
