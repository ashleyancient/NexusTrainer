using System;
using System.Collections.ObjectModel;
using Microsoft.Win32;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusTrainer.Models;
using NexusTrainer.Services;

namespace NexusTrainer.ViewModels;

public partial class ProfilesViewModel : ObservableObject
{
    private readonly IProfileService _profile;
    private readonly INotificationService _toast;
    private readonly CheatsViewModel _cheatsVm;

    public ObservableCollection<GameProfile> Profiles => _profile.Profiles;

    [ObservableProperty] private GameProfile? _selected;

    public ProfilesViewModel(IProfileService profile, INotificationService toast, CheatsViewModel cheatsVm)
    {
        _profile = profile; _toast = toast; _cheatsVm = cheatsVm;
    }

    [RelayCommand]
    private void Load(GameProfile? p)
    {
        if (p is null) return;
        _cheatsVm.SetActiveProfile(p);
        _toast.Show($"Загружен профиль: {p.Name}", ToastType.Success);
    }

    [RelayCommand]
    private void Delete(GameProfile? p)
    {
        if (p is null) return;
        _profile.Delete(p);
        _toast.Show($"Удалён: {p.Name}", ToastType.Warning);
    }

    [RelayCommand]
    private void Export(GameProfile? p)
    {
        if (p is null) return;
        var path = _profile.Export(p);
        _toast.Show($"Экспорт: {path}", ToastType.Success);
    }

    [RelayCommand]
    private void Import()
    {
        var dlg = new OpenFileDialog { Filter = "NEXUS profile|*.json" };
        if (dlg.ShowDialog() == true)
        {
            var p = _profile.Import(dlg.FileName);
            _toast.Show(p is null ? "Не удалось импортировать" : $"Импортирован: {p.Name}",
                p is null ? ToastType.Error : ToastType.Success);
        }
    }

    [RelayCommand]
    private void Create()
    {
        var dlg = new Views.Dialogs.CreateProfileDialog();
        if (dlg.ShowDialog() == true && dlg.Result is not null)
        {
            _profile.Save(dlg.Result);
            _toast.Show($"Создан профиль: {dlg.Result.Name}", ToastType.Success);
        }
    }
}
