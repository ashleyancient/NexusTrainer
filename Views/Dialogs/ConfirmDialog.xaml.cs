using System.Windows;
using System.Windows.Input;

namespace NexusTrainer.Views.Dialogs;

public partial class ConfirmDialog : Window
{
    public ConfirmDialog(string message)
    {
        InitializeComponent();
        Message.Text = message;
    }

    private void Drag(object sender, MouseButtonEventArgs e)
    { if (e.ChangedButton == MouseButton.Left) DragMove(); }

    private void CancelClick(object sender, RoutedEventArgs e)
    { DialogResult = false; Close(); }

    private void OkClick(object sender, RoutedEventArgs e)
    { DialogResult = true; Close(); }
}
