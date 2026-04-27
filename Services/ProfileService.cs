using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using NexusTrainer.Models;

namespace NexusTrainer.Services;

public interface IProfileService
{
    ObservableCollection<GameProfile> Profiles { get; }
    void LoadAll();
    void Save(GameProfile profile);
    void Delete(GameProfile profile);
    string Export(GameProfile profile);
    GameProfile? Import(string path);
}

public sealed class ProfileService : IProfileService
{
    private static readonly string FolderPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "NexusTrainer", "Profiles");

    private static readonly JsonSerializerSettings JsonOpts = new()
    {
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore
    };

    private readonly ILogService _log;
    public ObservableCollection<GameProfile> Profiles { get; } = new();

    public ProfileService(ILogService log)
    {
        _log = log;
        Directory.CreateDirectory(FolderPath);
    }

    public void LoadAll()
    {
        Profiles.Clear();
        foreach (var file in Directory.EnumerateFiles(FolderPath, "*.json"))
        {
            try
            {
                var p = JsonConvert.DeserializeObject<GameProfile>(File.ReadAllText(file), JsonOpts);
                if (p is not null) Profiles.Add(p);
            }
            catch (Exception ex)
            {
                _log.Error("Profile", $"Не удалось прочитать {Path.GetFileName(file)}: {ex.Message}");
            }
        }
        _log.Info("Profile", $"Загружено профилей: {Profiles.Count}");
    }

    public void Save(GameProfile profile)
    {
        profile.ModifiedAt = DateTime.Now;
        var path = Path.Combine(FolderPath, $"{profile.Id}.json");
        File.WriteAllText(path, JsonConvert.SerializeObject(profile, JsonOpts));

        if (!Profiles.Contains(profile)) Profiles.Add(profile);
        _log.Success("Profile", $"Профиль сохранён: {profile.Name}");
    }

    public void Delete(GameProfile profile)
    {
        var path = Path.Combine(FolderPath, $"{profile.Id}.json");
        if (File.Exists(path)) File.Delete(path);
        Profiles.Remove(profile);
        _log.Warn("Profile", $"Профиль удалён: {profile.Name}");
    }

    public string Export(GameProfile profile)
    {
        var dest = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            $"{profile.Name}.nexus.json");
        File.WriteAllText(dest, JsonConvert.SerializeObject(profile, JsonOpts));
        _log.Success("Profile", $"Экспорт: {dest}");
        return dest;
    }

    public GameProfile? Import(string path)
    {
        try
        {
            var p = JsonConvert.DeserializeObject<GameProfile>(File.ReadAllText(path), JsonOpts);
            if (p is null) return null;
            p.Id = Guid.NewGuid();   // новый идентификатор, чтобы не перезаписать
            Save(p);
            return p;
        }
        catch (Exception ex)
        {
            _log.Error("Profile", $"Ошибка импорта: {ex.Message}");
            return null;
        }
    }
}
