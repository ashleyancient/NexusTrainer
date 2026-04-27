using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using NexusTrainer.ViewModels;

namespace NexusTrainer.Views;

public partial class HotkeysView : UserControl
{
    private HotkeysViewModel? Vm => DataContext as HotkeysViewModel;

    public HotkeysView()
    {
        InitializeComponent();
        if (App.Services is not null)
            DataContext = App.Services.GetRequiredService<HotkeysViewModel>();

        PreviewKeyDown += HotkeysView_PreviewKeyDown;
        Focusable = true;
    }

    private void HotkeysView_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Vm is null || !Vm.IsRecording || Vm.Selected is null) return;
        if (e.Key is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt
                  or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin)
            return;

        Vm.Selected.Modifiers = Keyboard.Modifiers;
        Vm.Selected.Key = e.Key;
        Vm.IsRecording = false;
        e.Handled = true;
    }
}
