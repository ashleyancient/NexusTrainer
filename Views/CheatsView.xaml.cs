using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using NexusTrainer.Models;
using NexusTrainer.ViewModels;

namespace NexusTrainer.Views;

public partial class CheatsView : UserControl
{
    private CheatsViewModel? Vm => DataContext as CheatsViewModel;

    public CheatsView()
    {
        InitializeComponent();
        if (App.Services is not null)
            DataContext = App.Services.GetRequiredService<CheatsViewModel>();
    }

    private void Cat_Character(object s, RoutedEventArgs e) { if (Vm is not null) Vm.ActiveCategory = CheatCategory.Character; }
    private void Cat_Resources(object s, RoutedEventArgs e) { if (Vm is not null) Vm.ActiveCategory = CheatCategory.Resources; }
    private void Cat_Speed(object s, RoutedEventArgs e) { if (Vm is not null) Vm.ActiveCategory = CheatCategory.Speed; }
    private void Cat_Items(object s, RoutedEventArgs e) { if (Vm is not null) Vm.ActiveCategory = CheatCategory.Items; }
    private void Cat_World(object s, RoutedEventArgs e) { if (Vm is not null) Vm.ActiveCategory = CheatCategory.World; }
}
