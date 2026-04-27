using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using NexusTrainer.ViewModels;

namespace NexusTrainer.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        if (App.Services is not null)
            DataContext = App.Services.GetRequiredService<SettingsViewModel>();
    }
}
