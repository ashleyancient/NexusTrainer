using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using NexusTrainer.Models;
using NexusTrainer.Services;

namespace NexusTrainer.ViewModels;

public partial class LogViewModel : ObservableObject
{
    private readonly ILogService _log;
    private readonly INotificationService _toast;

    public ObservableCollection<LogEntry> Entries => _log.Entries;
    public ICollectionView EntriesView { get; }

    [ObservableProperty] private string _search = string.Empty;
    [ObservableProperty] private bool _showInfo = true;
    [ObservableProperty] private bool _showSuccess = true;
    [ObservableProperty] private bool _showWarning = true;
    [ObservableProperty] private bool _showError = true;

    public LogViewModel(ILogService log, INotificationService toast)
    {
        _log = log; _toast = toast;
        EntriesView = CollectionViewSource.GetDefaultView(Entries);
        EntriesView.Filter = FilterPredicate;
    }

    private bool FilterPredicate(object o)
    {
        if (o is not LogEntry e) return false;
        bool passLevel = e.Level switch
        {
            LogLevel.Info => ShowInfo,
            LogLevel.Success => ShowSuccess,
            LogLevel.Warning => ShowWarning,
            LogLevel.Error => ShowError,
            _ => true
        };
        if (!passLevel) return false;
        if (string.IsNullOrWhiteSpace(Search)) return true;
        return e.Message.Contains(Search, System.StringComparison.OrdinalIgnoreCase)
               || e.Category.Contains(Search, System.StringComparison.OrdinalIgnoreCase);
    }

    partial void OnSearchChanged(string value) => EntriesView.Refresh();
    partial void OnShowInfoChanged(bool value) => EntriesView.Refresh();
    partial void OnShowSuccessChanged(bool value) => EntriesView.Refresh();
    partial void OnShowWarningChanged(bool value) => EntriesView.Refresh();
    partial void OnShowErrorChanged(bool value) => EntriesView.Refresh();

    [RelayCommand]
    private void Clear() { _log.Clear(); _toast.Show("Журнал очищен", ToastType.Info); }

    [RelayCommand]
    private void Export()
    {
        var dlg = new SaveFileDialog { Filter = "Text|*.txt", FileName = "nexus_log.txt" };
        if (dlg.ShowDialog() == true)
        {
            _log.Export(dlg.FileName);
            _toast.Show("Журнал экспортирован", ToastType.Success);
        }
    }
}
