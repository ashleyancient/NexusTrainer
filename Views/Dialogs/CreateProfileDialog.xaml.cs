using System.Windows;
using System.Windows.Input;
using NexusTrainer.Models;

namespace NexusTrainer.Views.Dialogs;

public partial class CreateProfileDialog : Window
{
    public GameProfile? Result { get; private set; }

    public CreateProfileDialog() => InitializeComponent();

    private void Drag(object sender, MouseButtonEventArgs e)
    { if (e.ChangedButton == MouseButton.Left) DragMove(); }

    private void CancelClick(object sender, RoutedEventArgs e)
    { DialogResult = false; Close(); }

    private void CreateClick(object sender, RoutedEventArgs e)
    {
        Result = new GameProfile
        {
            Name = NameBox.Text,
            ProcessName = ProcBox.Text,
            IconGlyph = GlyphBox.Text,
            Tags = TagsBox.Text
        };
        DialogResult = true;
        Close();
    }
}
