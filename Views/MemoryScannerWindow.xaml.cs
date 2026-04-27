using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace NexusTrainer.Views;

public partial class MemoryScannerWindow : Window
{
    public sealed class ScanResult
    {
        public string Address { get; init; } = "—";
        public string Type { get; init; } = "—";
        public string Value { get; init; } = "—";
    }

    public ObservableCollection<ScanResult> Results { get; } = new();

    public MemoryScannerWindow()
    {
        InitializeComponent();
        DataContext = this;
    }

    private void Drag(object sender, MouseButtonEventArgs e)
    { if (e.ChangedButton == MouseButton.Left) DragMove(); }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();

    private void Scan(object sender, RoutedEventArgs e)
    {
        // Демонстрационные данные: на реальном скане здесь шёл бы проход по регионам памяти.
        Results.Clear();
        for (int i = 0; i < 8; i++)
            Results.Add(new ScanResult
            {
                Address = $"0x{(0x140000 + i * 0x12):X8}",
                Type = (TypeBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Int32",
                Value = ValueBox.Text
            });
        CountLabel.Text = Results.Count.ToString();
    }

    private void RescanClick(object sender, RoutedEventArgs e)
    {
        // Фильтрация: в реальности отбрасываем адреса, где значение изменилось.
        while (Results.Count > 3) Results.RemoveAt(Results.Count - 1);
        CountLabel.Text = Results.Count.ToString();
    }

    private void ResetClick(object sender, RoutedEventArgs e)
    {
        Results.Clear();
        CountLabel.Text = "0";
    }
}
